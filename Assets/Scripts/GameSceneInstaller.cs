using UnityEngine;
using Zenject;

public class GameSceneInstaller : MonoInstaller
{
    [SerializeField] private PartRandomizer partRandomizer;
    [SerializeField] private OrderRandomizer orderRandomizer;
    [SerializeField] private GameLogic gameLogic;
    [SerializeField] private OrderController orderController;
    [SerializeField] private DialoguePlayer dialoguePlayer;
    [SerializeField] private ScreenFader screenFader;
    [SerializeField] private RythmGame rythmGame;
    [SerializeField] private BodyGenerator bodyGenerator;
    [SerializeField] private ImageSelector imageSelector;
    
    public override void InstallBindings()
    {
        Container.Bind<PartRandomizer>().FromInstance(partRandomizer); 
        Container.Bind<OrderRandomizer>().FromInstance(orderRandomizer); 
        Container.Bind<OrderController>().FromInstance(orderController); 
        Container.Bind<GameLogic>().FromInstance(gameLogic); 
        Container.Bind<DialoguePlayer>().FromInstance(dialoguePlayer); 
        Container.Bind<RythmGame>().FromInstance(rythmGame); 
        Container.Bind<BodyGenerator>().FromInstance(bodyGenerator); 
        Container.Bind<ScreenFader>().FromInstance(screenFader); 
        Container.Bind<ImageSelector>().FromInstance(imageSelector);
        Debug.Log("BindingInstaller");
    }

}
