using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class PlayFabLogin : MonoBehaviour
{
    private Data data;
    public void Start()
    {
        //     /*
        //     Please change the titleId below to your own titleId from PlayFab Game Manager.
        //     If you have already set the value in the Editor Extensions, this can be skipped.
        //     */
        data = this.GetComponent<Data>();
    }

    private void OnLoginSuccess(LoginResult result)
    {
        data.SetId(result.PlayFabId);
    }

    private void OnLoginFailure(PlayFabError error)
    {
    }
}