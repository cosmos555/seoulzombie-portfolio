using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using Firebase.Messaging;
using System.Threading.Tasks;

public class GoogleFire : MonoBehaviour
{
    private Firebase.FirebaseApp app;

    // Start is called before the first frame update
    private async void Start()
    {
        //     // Create and hold a reference to your FirebaseApp,
        //     // where app is a Firebase.FirebaseApp property of your application class.
           
           
        //     // Set a flag here to indicate whether Firebase is ready to use by your app.
        //     // Firebase Unity SDK is not safe to use here.


        //     // Peek at the status and see if we need to try to fix dependencies.
        //         // Firebase initialization 계속 진행

        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if(dependencyStatus != DependencyStatus.Available) {
            return;
        }


        Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
        Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;

    }

    public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token) {
    }

    public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e) {
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
