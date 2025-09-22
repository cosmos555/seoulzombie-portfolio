using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Chat;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class Chat : MonoBehaviour, IChatClientListener
{
    private string _playFabPlayerIdCache;

    public ChatClient chatClient;

    private float tempTime = 0f;
    private bool connected = false;
    public bool Connected{
        get{return connected;}
    }
    private bool backup = false;

    private bool clean = true;


    private string[] channels = new string[0];
    // Start is called before the first frame update
    void Start()
    {
        Global.chat = this;
    }

    /// <summary>To avoid that the Editor becomes unresponsive, disconnect all Photon connections in OnDestroy.</summary>
    public void OnDestroy()
    {
        if (this.chatClient != null)
        {
            this.chatClient.Disconnect();
        }
    }

    /// <summary>To avoid that the Editor becomes unresponsive, disconnect all Photon connections in OnApplicationQuit.</summary>
    public void OnApplicationQuit()
	{
		if (this.chatClient != null)
		{
			this.chatClient.Disconnect();
		}
	}
	
	public void Update()
	{
		if (this.chatClient != null)
		{
			this.chatClient.Service(); // make sure to call this regularly! it limits effort internally, so calling often is ok!
		}


        if(!this.clean){
            if(Global.online == null){
                this.CleanUpChannel();
            }
        }

		
		// // check if we are missing context, which means we got kicked out to get back to the Photon Demo hub.
		
	}

    public void Connect(string userName)
    {
        Calc.Log("Chat connecting " + PhotonNetwork.PhotonServerSettings.ChatAppID+" "+userName);
        chatClient = new ChatClient( this );
        // Set your favourite region. "EU", "US", and "ASIA" are currently supported.

        
         _playFabPlayerIdCache = userName;

        PlayFabClientAPI.GetPhotonAuthenticationToken(new GetPhotonAuthenticationTokenRequest()
        {
            PhotonApplicationId = PhotonNetwork.PhotonServerSettings.ChatAppID
        }, AuthenticateWithPhoton, OnPlayFabError);

        
    }

    private void AuthenticateWithPhoton(GetPhotonAuthenticationTokenResult obj) {
        LogMessage("Photon token acquired: " + obj.PhotonCustomAuthenticationToken + "  Authentication complete.");
        
        Photon.Chat.AuthenticationValues customAuth = new Photon.Chat.AuthenticationValues(_playFabPlayerIdCache);
        
        customAuth.AuthType = Photon.Chat.CustomAuthenticationType.Custom;
        customAuth.AddAuthParameter("username", _playFabPlayerIdCache);
        customAuth.AddAuthParameter("token", obj.PhotonCustomAuthenticationToken);

        chatClient.Connect(PhotonNetwork.PhotonServerSettings.ChatAppID, "1.0", customAuth);


        // //We set AuthType to custom, meaning we bring our own, PlayFab authentication procedure.
        // //We add "username" parameter. Do not let it confuse you: PlayFab is expecting this parameter to contain player PlayFab ID (!) and not username.

        // //We add "token" parameter. PlayFab expects it to contain Photon Authentication Token issues to your during previous step.

        // //We finally tell Photon to use this authentication parameters throughout the entire application.
        // //PhotonNetwork.AuthValues = customAuth;


    }

    private void OnPlayFabError(PlayFabError obj) {
        LogMessage(obj.GenerateErrorReport());
    }

    public void LogMessage(string message) {
    }


    public void DebugReturn(ExitGames.Client.Photon.DebugLevel level, string message)
	{
		if (level == ExitGames.Client.Photon.DebugLevel.ERROR)
		{
		}
		else if (level == ExitGames.Client.Photon.DebugLevel.WARNING)
		{
		}
		else
		{
		}
	}

    public void OnDisconnected ()
    {
        Calc.Log("Chat disconnected TT");
        connected = false;
        backup = false;
        this.Connect(this._playFabPlayerIdCache);
    }

    public void OnConnected ()
    {
        Calc.Log("Chat connected");
        connected = true;
        this.chatClient.Subscribe( new string[] { "all" } ,-1);
    }

        
    public void CleanUpChannel(){
        if(connected){
            for(int i=0;i<channels.Length;i++){
                if(channels[i] == "all") continue;
                this.chatClient.Unsubscribe( new string[] { channels[i] } );
            }
            this.clean = true;
        }
    }

	
	public void OnChatStateChange(ChatState state)
	{
		// this method might become more useful in the future, when more complex states are being used.
		
		Calc.Log(state.ToString());

	}


    public void OnGetMessages (string channelName, string[] senders, object[] messages)
    {
        if(channelName == "all"){
            Global.soundManager.Play("Chat");
            string msgs = "";
            for ( int i = 0; i < senders.Length; i++ )
            {
                msgs += senders[i] + "=" + messages[i] + ", ";
                Global.controller.GetMessage(messages[i].ToString());

                string[] content = messages[i].ToString().Split('_');
                string msg = "";
                if(content.Length>1)
                    msg = content[2];
                else
                    msg = content[0];

                if(backup)
                {
                    //버블생성테스트
                    if(Global.data.PlayfabCharId == senders[i]){
                        TextBubble bubble = Instantiate(Global.controller.prefabList["TextBubble"], Global.player.transform).GetComponent<TextBubble>();
                        bubble.SetText(msg);
                    }

                    if(Global.online != null){
                        if(Global.online.DummyList.ContainsKey(senders[i])){
                            TextBubble bubble = Instantiate(Global.controller.prefabList["TextBubble"], Global.online.DummyList[senders[i]].transform).GetComponent<TextBubble>();
                            bubble.SetText(msg);
                        }
                    }
                }
                
                
            }


            backup = true;
        }
        else{
            if(Global.online != null){
                for ( int i = 0; i < senders.Length; i++ )
                {
                    
                    Global.online.SetOnlineData(senders[i], messages[i].ToString());


                }
            }
            
        }
        
    }

    public void OnPrivateMessage (string sender, object message, string channelName)
    {
        throw new System.NotImplementedException ();
    }

    public void OnSubscribed (string[] channels, bool[] results)
    {
        for(int i = 0; i < channels.Length; i++) {
            Calc.Log("Chat subscribed to " + channels[i]);
            if(channels[i] != "all") this.clean = false;

            if(!RuntimeArrayUtil.Contains(this.channels, channels[i]))
                RuntimeArrayUtil.Add<string>(ref this.channels, channels[i]);
        }
    }

    public void OnUnsubscribed (string[] channels)
    {
        for(int i = 0; i < channels.Length; i++) {
            Calc.Log("Chat unsubscribed to " + channels[i]);

            if(RuntimeArrayUtil.Contains(this.channels, channels[i]))
                RuntimeArrayUtil.Remove<string>(ref this.channels, channels[i]);
        }
    }

    public bool IsUnsubscribed (string channelName)
    {
        return RuntimeArrayUtil.Contains(channels, channelName);
    }

    public void OnUserSubscribed (string channel, string user)
    {
        throw new System.NotImplementedException ();
    }

    public void OnUserUnsubscribed (string channel, string user)
    {
        throw new System.NotImplementedException ();
    }

    public void OnStatusUpdate (string user, int status, bool gotMessage, object message)
    {
        throw new System.NotImplementedException ();
    }

}
