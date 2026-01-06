using UnityEngine;
using UnityEngine.Android;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;

public class PhotoPermission : MonoBehaviour
{
    public RawImage displayImage;
    public List<Texture2D> textures = new List<Texture2D>();
    public void AskPermission()
    {
        // Check if the permission is already granted
        if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageRead))
        {
            // If not, request the permission
            Permission.RequestUserPermission(Permission.ExternalStorageRead);
        }
        else
        {
            // Permission already granted, you can proceed with accessing the photos
            if (NativeGallery.CanSelectMultipleFilesFromGallery())
            {
                
            }

            for (int j = 0; j < 6; j++)
            {
                StartCoroutine(PickImageFromGallery());
                Debug.Log($"Loading Image {j}");
            }
            
        }
    }


    IEnumerator PickImageFromGallery()
    {
        yield return NativeGallery.GetImagesFromGallery((paths) =>
        {
            if (paths != null)
            {
                foreach (string p in paths)
                {
                    Texture2D texture = NativeGallery.LoadImageAtPath(p, maxSize: 1024);
                    if (texture == null)
                    {
                        Debug.Log("Couldn't load texture from " + p);
                        return;
                    }

                    // Display the image in a UI element (e.g., RawImage)
                    textures.Add(texture);
                    //displayImage.SetNativeSize();
                }
            }
            
        });
        
        // Wait until the user selects a photo
        // yield return NativeGallery.GetImageFromGallery((path) =>
        // {
        //     if (path != null)
        //     {
        //         if (NativeGallery.CanSelectMultipleFilesFromGallery())
        //         {
        //             NativeGallery.GetImagesFromGallery((paths) =>
        //             {
        //                 if (paths != null)
        //                 {
        //                     foreach (string p in paths)
        //                     {
        //                         Texture2D texture = NativeGallery.LoadImageAtPath(p, maxSize: 1024);
        //                         if (texture == null)
        //                         {
        //                             Debug.Log("Couldn't load texture from " + p);
        //                             return;
        //                         }
        //
        //                         // Display the image in a UI element (e.g., RawImage)
        //                         textures.Add(texture);
        //                         //displayImage.SetNativeSize();
        //                     }
        //                 }
        //             });
        //         }
        //         else
        //         {
        //             // Load the image into a Texture2D
        //             
        //             Texture2D texture = NativeGallery.LoadImageAtPath(path, maxSize: 1024);
        //             if (texture == null)
        //             {
        //                 Debug.Log("Couldn't load texture from " + path);
        //                 return;
        //             }
        //
        //             // Display the image in a UI element (e.g., RawImage)
        //             displayImage.texture = texture;
        //             textures.Add(texture);
        //             //displayImage.SetNativeSize();
        //             
        //             
        //             
        //         }
        //         
        //     }
        // });
    }
}