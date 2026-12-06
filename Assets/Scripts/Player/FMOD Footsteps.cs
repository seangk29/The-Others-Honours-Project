using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class FMODFootsteps : MonoBehaviour
{
    private int materialValue;
    private RaycastHit rh;
    private float distance = 0.3f;
    private string EventPath = "event:/Footsteps2";
    private PARAMETER_ID paramID;
    private PARAMETER_ID paramID2;
    private LayerMask lm;
    //private Rigidbody rb;

    private void Start()
    {
        /*paramID.data1 =
        paramID.data2 =

        paramID2.data1 =
        paramID2.data2 =*/

        //rb = GetComponent<Rigidbody>(); 

        lm = LayerMask.GetMask("Ground");
    }

    void PlayRunEvent()
    {
        MaterialCheck();

        EventInstance Run = RuntimeManager.CreateInstance(EventPath);
        RuntimeManager.AttachInstanceToGameObject(Run, transform, GetComponent<Rigidbody>());

        Run.setParameterByName("Terrain", materialValue);
        Run.setParameterByName("WalkRun", 1, false);

       // Run.setParameterByID(paramID2, 1, false);

        Run.start();
        Run.release();
    }


    void PlayWalkEvent()
    {
        MaterialCheck();

        EventInstance Walk = RuntimeManager.CreateInstance(EventPath);
        RuntimeManager.AttachInstanceToGameObject(Walk, transform, GetComponent<Rigidbody>());

        Walk.setParameterByName("Terrain", materialValue);
        Walk.setParameterByName("WalkRun", 1, false);

        //Walk.setParameterByID(paramID2, 1, false);

        Walk.start();
        Walk.release();
    }

    void MaterialCheck()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out rh, distance, lm))
        {
            switch (rh.collider.tag)
            {
                case "Concrete":
                    materialValue = 0;
                    break;
                case "Snow":
                    materialValue = 1;
                    break;

            }
        }
    }
}
