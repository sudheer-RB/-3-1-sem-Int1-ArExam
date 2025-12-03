
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class TrackImage : MonoBehaviour
{
    [SerializeField]
    ARTrackedImageManager imgManager;
    [SerializeField]
    private List<GameObject> trackedObjList=new List<GameObject>();

    private Dictionary<string, GameObject> trackedObjDit = new Dictionary<string, GameObject>();


    private void Awake()
    {
        imgManager = GetComponent<ARTrackedImageManager>();

        foreach(GameObject go  in trackedObjList)
        {
            if (go != null)
            {
                GameObject new_ar_obj=Instantiate(go);
                go.SetActive(false);
                new_ar_obj.name=go.name;
                trackedObjDit[new_ar_obj.name] = new_ar_obj;
            }
        }
        
        //trackable_object_dict["Cube"].GetComponent<AR_Tracked_Object>().target_obj = trackable_object_dict["Sphere"];
    }


    private void OnEnable()
    {
        imgManager.trackedImagesChanged += On_Changed;
    }
    private void OnDisable()
    {
        imgManager.trackedImagesChanged -= On_Changed;
    }
    private void On_Changed(ARTrackedImagesChangedEventArgs tracked_img_events)
    {
        foreach (var img in tracked_img_events.added)
        {
            Update_Image_Object(img);
        }
        foreach (var img in tracked_img_events.updated)
        {
            Update_Image_Object(img);
        }
        foreach (var img in tracked_img_events.removed)
        {
            Update_Image_Object(img);
        }
    }

    private void Update_Image_Object(ARTrackedImage img)
    {
        if (img == null)
            return;

        //here we are checking is image removed
        if (img.trackingState == TrackingState.None || img.trackingState == TrackingState.Limited)
        {
            //trackable_object_dict[img.referenceImage.name].SetActive(false);
            return;
        }
        if (img.trackingState == TrackingState.Tracking)
        {
            trackedObjDit[img.referenceImage.name].SetActive(true);
            trackedObjDit[img.referenceImage.name].transform.position = img.transform.position;
            trackedObjDit[img.referenceImage.name].transform.rotation = img.transform.rotation;
        }
    }

    
}
