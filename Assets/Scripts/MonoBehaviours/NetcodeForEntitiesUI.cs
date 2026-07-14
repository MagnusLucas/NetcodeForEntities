using System.Text.RegularExpressions;
using TMPro;
using Unity.Entities;
using Unity.NetCode;
using Unity.Networking.Transport;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NetcodeForEntitiesUI : MonoBehaviour {

    [SerializeField] private Button startServerButton;
    [SerializeField] private Button joinGameButton;
    [SerializeField] private TMP_InputField hostAdressInputField;

    private void Awake() {
        startServerButton.onClick.AddListener(StartServer);
        joinGameButton.onClick.AddListener(JoinGame);
    }

    private void RemoveDefaultWorld() {

        foreach (World world in World.All) {
            if (world.Flags == WorldFlags.Game) {
                world.Dispose();
                break;
            }
        }
    }

    private void StartServer() {
        World serverWorld = ClientServerBootstrap.CreateServerWorld("ServerWorld");
        World clientWorld = ClientServerBootstrap.CreateClientWorld("ClientWorld");

        RemoveDefaultWorld();

        if (World.DefaultGameObjectInjectionWorld == null) {
            World.DefaultGameObjectInjectionWorld = serverWorld;
        }

        SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);

        ushort port = 7979;

        RefRW<NetworkStreamDriver> serverNetworkStreamDriver = 
            serverWorld.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver)).GetSingletonRW<NetworkStreamDriver>();
        serverNetworkStreamDriver.ValueRW.Listen(NetworkEndpoint.AnyIpv4.WithPort(port));

        NetworkEndpoint connectNetworkEndpoint = NetworkEndpoint.LoopbackIpv4.WithPort(port);

        RefRW<NetworkStreamDriver> clientNetworkStreamDriver =
            clientWorld.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver)).GetSingletonRW<NetworkStreamDriver>();
        clientNetworkStreamDriver.ValueRW.Connect(clientWorld.EntityManager, connectNetworkEndpoint);
    }

    private void JoinGame() {

        string ip = hostAdressInputField.text;
        if (!Regex.IsMatch(ip, "^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$")) {
            Debug.Log("Invalid ipv4 address!");
            return;
        }


        World clientWorld = ClientServerBootstrap.CreateClientWorld("ClientWorld");

        RemoveDefaultWorld();

        if (World.DefaultGameObjectInjectionWorld == null) {
            World.DefaultGameObjectInjectionWorld = clientWorld;
        }

        SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);

        ushort port = 7979;


        

        NetworkEndpoint connectNetworkEndpoint = NetworkEndpoint.Parse(ip, port);

        RefRW<NetworkStreamDriver> clientNetworkStreamDriver =
            clientWorld.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver)).GetSingletonRW<NetworkStreamDriver>();
        clientNetworkStreamDriver.ValueRW.Connect(clientWorld.EntityManager, connectNetworkEndpoint);
    }
}
