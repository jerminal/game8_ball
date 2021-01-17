using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace EasyRopeBridge // Use own namespace to avoid conflicts with other assets.
{
    public class plankton : MonoBehaviour
    {
        [Header("Plank Settings")]
        [Tooltip("Best results are up to 50 planks.  If you remove the slider and exceed this, you may see unpredictable results.")]
        [Range(5, 50)] public int plankNumber = 50;            // Stores total number of planks, as specified in the inspector.

        [Tooltip("Best results are up to a 1.1 gap.  If you remove the slider and exceed this, you may see unpredictable results.")]
        [Range(0.65f, 0.85f)] public float _plankGap = 1.0f;      // Distance between planks.

        [Tooltip("Best results are up to a 10 plank width.  If you remove the slider and exceed this, you may see unpredictable results.")]
        [Range(0.25f, 4f)] public float plankWidth = 4.0f;    // Define width (Z) of plank.

        //[Space(10)]

        //[Header("Bridge Settings")]
        //[Tooltip("Do you want a straight wooden bridge, or a rope bridge that hangs down and reacts to physics?")]
        private bool rigidPlatform = false;                      // Create level bridge with no hinge joints.

        //[SerializeField] 
        private bool includeHandRails = false;  // Add hand rail ropes.

        //[SerializeField] 
        private bool includeEndPosts = false;   // Add end posts.

        //[Space(10)]

        //[SerializeField] 
        private bool autoRenameBridge = true;  // Rename bridge object automatically, to ensure when you drag object to create prefab, different bridge types are easily identifiable.

        private GameObject _planky;                             // Stores instantiated plank.
        private Vector3 _offsetPlankPosition;                   // Offset position for each plank.

        private Vector3 _offsetPostPosition1;                   // Offset position for endpost1;
        private Vector3 _offsetPostPosition2;                   // Offset position for endpost2;
        private Vector3 _offsetPostPosition3;                   // Offset position for endpost3;
        private Vector3 _offsetPostPosition4;                   // Offset position for endpost4;

        private int counter = 1;                                // Stores plank item number.

        private GameObject _endPostStart1;                      // Stores instantated endpost.
        private GameObject _endPostStart2;                      // Stores instantated endpost.
        private GameObject _endPostStart3;                      // Stores instantated endpost.
        private GameObject _endPostStart4;                      // Stores instantated endpost.

        private Transform topLeftRopeS;                         // Rope location for start rails.
        private Transform topRightRopeS;                        // Rope location for start rails.
        private Transform topLeftRopeE;                         // Rope location for end rails.
        private Transform topRightRopeE;                        // Rope location for end rails.

        List<GameObject> plankList = new List<GameObject>();    // List of planks.

        private string Bridgename;                              // Stores name of bridge that gets created after pressing Play.
        //
        [Header("Style Settings")]
        [SerializeField] private bool m_isOldStyle;
        [SerializeField] private GameObject[] m_planksNew;
        [SerializeField] private GameObject[] m_planksOld;

        // Add a menu item named "Easy Rope Bridge" to GameObject/3D Object menu with shortcut keys Alt+B.
        [MenuItem("GameObject/3D Object/Create Easy Rope Bridge &b", false, -1)]
        private static void CreateBridge()
        {
            var newBridge = new GameObject();                   // Create an empty game object in the Hierarchy
            newBridge.name = "EasyBridgeGenerator";             // Rename new object that generates the bridge when pressing Play.
            newBridge.AddComponent<plankton>();                 // Add the bridge-generating script to the new object.
        }

        void Start()
        {
            GenerateBridge();                                   // Run the code to generate the bridge per settings.
        }

        void GenerateBridge()
        {
            // Generate planks.
            for (int i = 0; i < plankNumber; i++)                                                                                           // Loop until all planks are generated.
            {
                if (rigidPlatform == false)         // If you selected a physics-based bridge...
                {
                    if (includeHandRails == false)  // ...WITHOUT handrails.
                    {
                        //_planky = (GameObject)Instantiate(Resources.Load("Planky_w_rope"));                                                 // Generate planks with hinge joints.
                        //
                        if (m_isOldStyle)
                        {
                            _planky = Instantiate(m_planksOld[UnityEngine.Random.Range(0, m_planksOld.Length)]);
                        }
                        else
                        {
                            _planky = Instantiate(m_planksNew[UnityEngine.Random.Range(0, m_planksNew.Length)]);
                        }
                        
                        Bridgename = "Ropebridge_" + plankNumber.ToString() + "_WithoutHandrails";                                          // Update bridge name.
                    }
                    else                            // ...WITH handrails.
                    {
                        _planky = (GameObject)Instantiate(Resources.Load("Planky_w_rope_and_rails"));                                       // Generate planks with hinge joints and rails.
                        Bridgename = "Ropebridge_" + plankNumber.ToString() + "_WithHandrails";                                             // Update bridge name.
                    }
                }
                else                                // If you selected a rigid bridge...
                {
                    if (includeHandRails == false)  // ...WITHOUT handrails.
                    {
                        _planky = (GameObject)Instantiate(Resources.Load("Planky_w_rope_RIGID"));                                           // Generate planks without hinge joints.
                        Bridgename = "Rigidbridge_" + plankNumber.ToString() + "_WithoutHandrails";                                         // Update bridge name.
                    }
                    else                            // ...WITH handrails.
                    {
                        _planky = (GameObject)Instantiate(Resources.Load("Planky_w_rope_RIGID_and_railsLOW"));                              // Generate planks without hinge joints, with rails.
                        Bridgename = "Rigidbridge_" + plankNumber.ToString() + "_WithHandrails";                                            // Update bridge name.
                    }
                }

                _planky.transform.position = transform.position;                                                                            // Set plank position.

                _planky.transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, _planky.transform.rotation.z);

                _planky.transform.parent = transform;                                                                                       // Set plank parent to be the 'PlanksGenerated' object.
                _offsetPlankPosition = new Vector3(transform.position.x + (_plankGap * i), transform.position.y, transform.position.z);     // Calculate plank offset position.
                _planky.transform.position = _offsetPlankPosition;                                                                          // Set offset position.
                _planky.transform.localScale = new Vector3(1, 1, plankWidth * (i % 2 > 0 ? 1 : -1));//0.8, 0.2                                                         // Resize planks according to inspector settings.

                if (i == 0)                                                                                                                 // If first plank...
                {
                    _planky.name = "PlankFirst";                                                                                            // Rename instantiated object to PlankFirst.
                    _planky.GetComponent<Rigidbody>().isKinematic = true;                                                                   // Set rigidbody kinematic for first plank.
                    Destroy(_planky.GetComponent<HingeJoint>());                                                                            // Remove hingejoint for first plank.

                    if (includeHandRails)                                                                                                   // If you chose to include handrails...
                    {
                        // ...find rails.
                        topLeftRopeS = transform.Find("PlankFirst/LeftRail");
                        topRightRopeS = transform.Find("PlankFirst/RightRail");

                        if (rigidPlatform == false)
                        {
                            // ...move rails up.
                            topLeftRopeS.transform.position += new Vector3(0f, 0.05f, 0f);
                            topRightRopeS.transform.position += new Vector3(0f, 0.05f, 0f);
                        }
                    }
                }
                else if (i < plankNumber - 1)                                                                                               // ...if not first or last plank...
                {
                    _planky.name = "Plank" + (i);                                                                                           // Rename instantiated object to "Plank" and plank number.
                }
                else                                                                                                                        // ...but if last plank...
                {
                    _planky.name = "PlankLast";                                                                                             // Rename instantiated object to PlankLast.
                    _planky.GetComponent<Rigidbody>().isKinematic = true;                                                                   // Set rigidbody kinematic for last plank.

                    if (includeHandRails)                                                                                                   // If you chose to include handrails...
                    {
                        // ...find rails.
                        topLeftRopeE = transform.Find("PlankLast/LeftRail");
                        topRightRopeE = transform.Find("PlankLast/RightRail");

                        if (rigidPlatform == false)
                        {
                            // ...move rails up.
                            topLeftRopeE.transform.position += new Vector3(0f, -0.05f, 0f);
                            topRightRopeE.transform.position += new Vector3(0f, -0.05f, 0f);
                        }
                    }
                }

                plankList.Add(_planky);                                                                                                     // Add this plank to the list.
            }

            // Add connected bodies to join planks together.
            HingeJoint[] hinges = transform.GetComponentsInChildren<HingeJoint>();                                                          // Store renderers from all children.
            foreach (HingeJoint h in hinges)                                                                                                // Loop through all renderers.
            {
                GameObject previousPlank = h.gameObject;

                if (counter == 2)                                                                                                           // If plank is first...
                {
                    h.connectedBody = GetComponentInChildren(typeof(Rigidbody)) as Rigidbody;
                }

                if (counter > 1 && counter < plankNumber + 2)                                                                               // If plank is not first or last...
                {
                    h.connectedBody = plankList[counter - 2].GetComponent<Rigidbody>();
                }

                if (counter == plankNumber + 2) // If plank is last...
                {
                    h.connectedBody = plankList[counter - 2].GetComponent<Rigidbody>();
                }
                counter++;
            }

            // Add end posts if enabled.
            if (includeEndPosts == true)
            {
                Bridgename = Bridgename + "WithEndposts";
                AddEndPosts();
            }
            else
            {
                Bridgename = Bridgename + "WithoutEndposts";
            }

            if (autoRenameBridge)                                                                                                            //
            {
                this.name = Bridgename;                                                                                                      // ...rename the bridge generating object before you create a prefab.
            }
            
            Destroy(GetComponent("plankton"));                                                                                              // Remove the bridge generator script, to allow creating of prefabs that do not include the script.
        }

        private void AddEndPosts()
        {
            // Start posts.
            _endPostStart1 = (GameObject)Instantiate(Resources.Load("EndPost"));                                                                    // Generate endpost.
            _endPostStart1.transform.position = transform.position;                                                                                 // Set endpost position.
            _endPostStart1.transform.parent = transform;                                                                                            // Set endpost parent to be the 'PlanksGenerated' object.
            _offsetPostPosition1 = new Vector3
                (transform.position.x - 0.98f, transform.position.y + 0.47f, transform.position.z + (0.435f * plankWidth));                         // Calculate endpost offset position.
            _endPostStart1.transform.position = _offsetPostPosition1;                                                                               // Set offset position.
            _endPostStart1.name = "EndpostStart(Left)";                                                                                             // Rename instantiated object

            _endPostStart2 = (GameObject)Instantiate(Resources.Load("EndPost"));                                                                    // Generate endpost.
            _endPostStart2.transform.position = transform.position;                                                                                 // Set endpost position.
            _endPostStart2.transform.parent = transform;                                                                                            // Set endpost parent to be the 'PlanksGenerated' object.
            _offsetPostPosition2 = new Vector3
                (transform.position.x - 0.98f, transform.position.y + 0.47f, transform.position.z - (0.45f * plankWidth));                          // Calculate endpost offset position.
            _endPostStart2.transform.position = _offsetPostPosition2;                                                                               // Set offset position.
            _endPostStart2.name = "EndpostStart(Right)";                                                                                            // Rename instantiated object

            // End posts.
            _endPostStart3 = (GameObject)Instantiate(Resources.Load("EndPost"));                                                                    // Generate endpost.
            _endPostStart3.transform.position = _planky.transform.position;                                                                         // Set endpost position.
            _endPostStart3.transform.parent = transform;                                                                                            // Set endpost parent to be the 'PlanksGenerated' object.
            _offsetPostPosition3 = new Vector3
                (_planky.transform.position.x + (_plankGap / 2) + 0.3f, transform.position.y + 0.47f, transform.position.z + (0.45f * plankWidth)); // Calculate endpost offset position.
            _endPostStart3.transform.position = _offsetPostPosition3;                                                                               // Set offset position.
            _endPostStart3.name = "EndpostEnd(Left)";                                                                                               // Rename instantiated object

            _endPostStart4 = (GameObject)Instantiate(Resources.Load("EndPost"));                                                                    // Generate endpost.
            _endPostStart4.transform.position = transform.position;                                                                                 // Set endpost position.
            _endPostStart4.transform.parent = transform;                                                                                            // Set endpost parent to be the 'PlanksGenerated' object.
            _offsetPostPosition4 = new Vector3
                (_planky.transform.position.x + (_plankGap / 2) + 0.3f, transform.position.y + 0.47f, transform.position.z - (0.45f * plankWidth)); // Calculate endpost offset position.
            _endPostStart4.transform.position = _offsetPostPosition4;                                                                               // Set offset position.
            _endPostStart4.name = "EndpostEnd(Right)";                                                                                              // Rename instantiated object
        }
    }
}
