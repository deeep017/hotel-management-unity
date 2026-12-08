using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        GameMenuScene,
        LoadingScene,
        GameScene
    }

    private static Scene TargetScene;

    public static void Load(Scene targetScene)
    {
        Loader.TargetScene = targetScene;
        SceneManager.LoadScene(Scene.LoadingScene.ToString());    
    }


    public static void LoaderCallback()
    {

        SceneManager.LoadScene(TargetScene.ToString());
    }

}
