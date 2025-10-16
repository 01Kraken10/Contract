// using UnityEditor;
// using UnityEditor.Callbacks;
// using UnityEngine;
// using Unity.Cinemachine;

// [InitializeOnLoad]
// public class ResetCinemachineOnPlayMode
// {
//     static ResetCinemachineOnPlayMode()
//     {
//         EditorApplication.playModeStateChanged += OnPlayModeChanged;
//     }

//     static void OnPlayModeChanged(PlayModeStateChange state)
//     {
//         if (state == PlayModeStateChange.ExitingPlayMode)
//         {
//             var vcam = GameObject.FindObjectOfType<CinemachineCamera>();
//             if (vcam != null)
//             {
//                 var perlin = vcam.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();
//                 if (perlin != null)
//                 {
//                     perlin.AmplitudeGain = 0f;
//                     perlin.FrequencyGain = 0f;

//                     EditorUtility.SetDirty(perlin); // Помечаем как "изменено"
//                     Debug.Log("Cinemachine параметры сброшены при выходе из Play Mode.");
//                 }
//             }
//         }
//     }
// }
