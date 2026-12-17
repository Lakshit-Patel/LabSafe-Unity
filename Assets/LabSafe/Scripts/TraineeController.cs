using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace LabSafe
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class TraineeController : MonoBehaviour
    {
        public Camera eyes;
        public float walkSpeed = 2.8f, mouseSensitivity = 2f;
        public Hazard[] stations;
        CharacterController body;
        float pitch, fall, started, completedElapsed, feedbackUntil;
        int complete, correct;
        bool briefing = true, results;
        string feedback = "";
        Hazard target, question;
        GUIStyle title, normal, small, muted, center, heading;
        Texture2D panel, line, accent, white, amber;
        void Start()
        {
            body = GetComponent<CharacterController>();
            LockCursor(false);
        }
        void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            var kb=Keyboard.current; var mouse=Mouse.current;
            if(kb==null || mouse==null) return;
            bool enter=kb.enterKey.wasPressedThisFrame, escape=kb.escapeKey.wasPressedThisFrame;
            bool click=mouse.leftButton.wasPressedThisFrame, inspect=kb.eKey.wasPressedThisFrame;
            bool a=kb.digit1Key.wasPressedThisFrame, b=kb.digit2Key.wasPressedThisFrame, restart=kb.rKey.wasPressedThisFrame;
            Vector2 look=mouse.delta.ReadValue()*(mouseSensitivity*.10f);
            float horizontal=(kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0);
            float vertical=(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0);
#else
            bool enter=Input.GetKeyDown(KeyCode.Return), escape=Input.GetKeyDown(KeyCode.Escape);
            bool click=Input.GetMouseButtonDown(0), inspect=Input.GetKeyDown(KeyCode.E);
            bool a=Input.GetKeyDown(KeyCode.Alpha1), b=Input.GetKeyDown(KeyCode.Alpha2), restart=Input.GetKeyDown(KeyCode.R);
            Vector2 look=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*mouseSensitivity;
            float horizontal=Input.GetAxisRaw("Horizontal"),vertical=Input.GetAxisRaw("Vertical");
#endif
            if(briefing)
            {
                if(enter || click){briefing=false;started=Time.time;LockCursor(true);}
                return;
            }
            if(results)
            {
                if(restart) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }
            if(question!=null)
            {
                if(escape) {question=null;LockCursor(true);return;}
                if(a || b)
                {
                    var reviewed=question;
                    if(reviewed.Review(a))
                    {
                        complete++;
                        if(reviewed.Correct) correct++;
                        feedback=(reviewed.Correct?"Correct. ":"Review needed. ")+reviewed.correction;
                        feedbackUntil=Time.time+6;
                    }
                    question=null;
                    if(stations!=null && complete==stations.Length)
                    {
                        completedElapsed=Time.time-started; results=true; LockCursor(false);
                    }
                    else LockCursor(true);
                }
                return;
            }
            if(escape) LockCursor(false);
            if(Cursor.lockState!=CursorLockMode.Locked)
            {
                target=null;
                if(click) LockCursor(true);
                return;
            }
            transform.Rotate(0,look.x,0);
            pitch=Mathf.Clamp(pitch-look.y,-85,85);
            eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
            Vector3 move=Vector3.ClampMagnitude(transform.right*horizontal+transform.forward*vertical,1);
            if(body.isGrounded && fall<0) fall=-2;
            fall+=Physics.gravity.y*Time.deltaTime;
            body.Move((move*walkSpeed+Vector3.up*fall)*Time.deltaTime);
            target=null;
            if(Physics.Raycast(eyes.transform.position,eyes.transform.forward,out RaycastHit hit,3.8f))
                target=hit.collider.GetComponentInParent<Hazard>();
            if(target!=null && !target.Resolved && inspect)
            {
                question=target;LockCursor(false);
            }
        }
        Texture2D Solid(Color c){var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();return t;}
        void Init()
        {
            if(normal!=null)return;
            panel=Solid(new Color(.025f,.065f,.085f,.97f));line=Solid(new Color(.15f,.27f,.30f,1));
            accent=Solid(new Color(.20f,.90f,.76f));white=Solid(Color.white);amber=Solid(new Color(.98f,.64f,.22f));
            normal=new GUIStyle(GUI.skin.label){fontSize=15,wordWrap=true,normal={textColor=Color.white}};
            title=new GUIStyle(normal){fontSize=25,fontStyle=FontStyle.Bold};
            heading=new GUIStyle(normal){fontSize=19,fontStyle=FontStyle.Bold};
            small=new GUIStyle(normal){fontSize=12};
            muted=new GUIStyle(normal){normal={textColor=new Color(.70f,.81f,.83f)}};
            center=new GUIStyle(title){alignment=TextAnchor.MiddleCenter};
        }
        void OnGUI()
        {
            Init();
            float w=Screen.width,h=Screen.height;
            int total=stations==null?0:stations.Length;
            if(briefing || question!=null || results)
            {
                float cw=Mathf.Min(540,w-26),ch=Mathf.Min(300,h-26),x=(w-cw)/2,y=(h-ch)/2;
                GUI.DrawTexture(new Rect(x,y,cw,ch),panel);
                GUI.DrawTexture(new Rect(x,y,cw,4),accent);
                if(briefing)
                {
                    GUI.Label(new Rect(x+18,y+15,cw-36,36),"LABSAFE | Training briefing",title);
                    GUI.Label(new Rect(x+18,y+56,cw-36,55),"Inspect four marked workplace findings. Choose the appropriate response at each station.",normal);
                    GUI.Label(new Rect(x+18,y+116,cw-36,65),"WASD  Move   |   Mouse  Look\nE  Inspect   |   1 / 2  Select response   |   Esc  Cancel",muted);
                    GUI.Label(new Rect(x+18,y+ch-48,cw-36,31),"Press ENTER or click to begin",heading);
                }
                else if(question!=null)
                {
                    GUI.Label(new Rect(x+18,y+12,cw-36,32),question.station,heading);
                    GUI.Label(new Rect(x+18,y+49,cw-36,48),question.issue,normal);
                    GUI.Label(new Rect(x+18,y+102,cw-36,57),"[1] "+question.choiceA,normal);
                    GUI.Label(new Rect(x+18,y+166,cw-36,62),"[2] "+question.choiceB,normal);
                    GUI.Label(new Rect(x+18,y+ch-33,cw-36,25),"Choose 1 or 2  |  Esc cancels",small);
                }
                else
                {
                    GUI.Label(new Rect(x+18,y+14,cw-36,36),"TRAINING COMPLETE",title);
                    GUI.Label(new Rect(x+18,y+57,cw-36,33),$"Accuracy: {(total>0?100*correct/total:0)}%  ({correct}/{total})",heading);
                    GUI.Label(new Rect(x+18,y+94,cw-36,25),$"Stations reviewed: {complete}/{total}",normal);
                    GUI.Label(new Rect(x+18,y+121,cw-36,25),$"Time: {Mathf.FloorToInt(completedElapsed)} seconds",normal);
                    GUI.Label(new Rect(x+18,y+152,cw-36,65),correct==total?"All responses correct.":"Review the corrective feedback and repeat the exercise to improve.",muted);
                    GUI.Label(new Rect(x+18,y+ch-44,cw-36,26),"Press R to repeat training",heading);
                }
                return;
            }
            float margin=14,hudW=Mathf.Min(286,w-28);
            GUI.DrawTexture(new Rect(margin,margin,hudW,142),panel);
            GUI.Label(new Rect(26,21,hudW-24,33),"LABSAFE",title);
            GUI.Label(new Rect(26,55,hudW-24,22),"Laboratory training",muted);
            GUI.DrawTexture(new Rect(26,79,hudW-24,4),line);
            if(total>0)GUI.DrawTexture(new Rect(26,79,(hudW-24)*complete/total,4),accent);
            GUI.Label(new Rect(26,88,hudW-24,23),$"{complete}/{total} reviewed  |  {correct} correct",normal);
            GUI.Label(new Rect(26,113,hudW-24,38),"WASD Move | Mouse Look\nE Inspect | Esc Cursor",small);
            GUI.Label(new Rect(w/2-15,h/2-15,30,30),"+",center);
            float cardW=Mathf.Min(465,w-28),left=(w-cardW)/2;
            if(target!=null)
            {
                GUI.DrawTexture(new Rect(left,h-124,cardW,110),panel);
                GUI.Label(new Rect(left+12,h-117,cardW-24,29),target.station,heading);
                GUI.Label(new Rect(left+12,h-86,cardW-24,50),target.Resolved?target.correction:target.issue,normal);
                GUI.Label(new Rect(left+12,h-35,cardW-24,20),target.Resolved?"REVIEWED":"[E] Inspect and respond",small);
            }
            else if(Time.time<feedbackUntil)
            {
                GUI.DrawTexture(new Rect(left,h-96,cardW,82),panel);
                GUI.Label(new Rect(left+12,h-87,cardW-24,67),feedback,normal);
            }
        }
    }
}
