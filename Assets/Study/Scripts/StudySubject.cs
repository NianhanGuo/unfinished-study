using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StudySubject : MonoBehaviour {
    public string title; public int index; public Transform focus;
    [NonSerialized] public float progress;
}
