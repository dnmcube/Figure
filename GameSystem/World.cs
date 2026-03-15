
using Domain;

namespace GameSystem;

public class World
{
    private GameStates GameStatus = GameStates.Menu;
    public GameState GameState = GameState.Idle;
    public  Vector2Int WindowSize { get; private set; } = new Vector2Int(800, 800);
    public Vector2Int BoardSize { get; private set; } = new Vector2Int(8, 8);
    
    
   
    
    public readonly ComponentsStorage<FigureComponent> Figures = new ();
    public readonly ComponentsStorage<PositionComponent> Positions = new ();
    public readonly ComponentsStorage<ScaleComponent> Scale = new ();
    public readonly ComponentsStorage<AnimateComponent> Animation = new ();
    public readonly ComponentsStorage<SelectedComponent> Selected = new ();
    public readonly ComponentsStorage<DestroyComponent> Destroy = new ();
    public readonly ComponentsStorage<MatchComponent> MatchTag = new ();
    public readonly ComponentsStorage<BonusComponent> Bonus = new ();
    public readonly ComponentsStorage<BonusBombTag> BonusBomb = new ();
    public readonly ComponentsStorage<BonusLineTag> BonusLine = new ();
    public readonly ComponentsStorage<BonusCreateRequest> BonusCreateRequest = new ();
    public readonly ComponentsStorage<BonusActivateRequest> BonusActivateRequest = new ();
    public readonly ComponentsStorage<LineWaveComponent> LineWave = new ();
    public readonly ComponentsStorage<BombComponent> Bomb = new ();
    public readonly EventStorage<SwapEventComponent> SwapEventComponent = new ();
    public readonly EventStorage<SwapBackEventComponent> SwapBackEventComponent = new ();


    public BoardComponent BoardComponent;

    public BoardSystem BoardSystem; 
    private SpawnSystem SpawnSystem ; 
    private GravitySystem GravitySystem ;
    private FindMatchSystem FindMatchSystem;
    private DestroySystem DestroySystem;
    public InputSystem InputSystem;
    private SwapSystem SwapSystem;
    private SwapBackSystem SwapBackSystem;
    private AnimateSystem AnimateSystem;
    private BonusSystemActivate BonusSystemActivate;
    private LineWaveSystem LineWaveSystem;
    private SelectionAnimationSystem SelectionAnimationSystem;
    private CreateBonusSystem CreateBonusSystem;
    private BombSystem BombSystem;
    
    public void Start(Action? graphic, IObserver graphicLogic)
    {
        BoardComponent = new ( 
            WindowSize.X / BoardSize.X,  
            WindowSize.Y / BoardSize.Y
            );
   
    
        BoardSystem= new BoardSystem();
        BoardSystem.Subscribe(graphicLogic);
        BoardSystem.CreateBoard(this);

        InputSystem = new InputSystem(this);
        
        SpawnSystem = new SpawnSystem();
        SpawnSystem.Subscribe(graphicLogic);

        GravitySystem = new GravitySystem();

        AnimateSystem = new AnimateSystem();
        AnimateSystem.Subscribe(graphicLogic);

        BonusSystemActivate = new BonusSystemActivate();

        SelectionAnimationSystem = new SelectionAnimationSystem();
        SelectionAnimationSystem.Subscribe(graphicLogic);

        FindMatchSystem = new FindMatchSystem();
        FindMatchSystem.Subscribe(graphicLogic);

        DestroySystem = new DestroySystem();
        DestroySystem.Subscribe(graphicLogic);

        SwapSystem = new SwapSystem();
        SwapSystem.Subscribe(graphicLogic);

        LineWaveSystem = new LineWaveSystem();
        LineWaveSystem.Subscribe(graphicLogic);

        BombSystem = new BombSystem();

        SwapBackSystem = new SwapBackSystem();

        CreateBonusSystem = new CreateBonusSystem();
        CreateBonusSystem.Subscribe(graphicLogic);
        
        GameStatus = GameStates.Playing;
        GameState = GameState.Spawning;

        float deltaTime = 0;

        graphic?.Invoke();
    }
    
    public void Update(float dt)
    {
        float deltaTime = dt;
        
        SpawnSystem.Update(this, deltaTime);
        AnimateSystem.Update(this, deltaTime);
        SelectionAnimationSystem.Update(this, deltaTime);
        FindMatchSystem.Update(this, deltaTime);
        CreateBonusSystem.Update(this, deltaTime);
        BonusSystemActivate.Update(this, deltaTime);
        LineWaveSystem.Update(this, deltaTime);
        BombSystem.Update(this, deltaTime);
        DestroySystem.Update(this, deltaTime);
        GravitySystem.Update(this, deltaTime);

        SwapSystem.Update(this, deltaTime);
        SwapBackSystem.Update(this, deltaTime);
            
    }
    
    public void DestroyEntity(Entity entity)
    {
        var index = Positions.EntityIndex[entity.Id];
        var position = Positions.Components[index];
   
        BoardComponent.EntityOnBoard[position.OnBoardPosition.X][position.OnBoardPosition.Y] = null;

        Positions.Remove(entity);
        Scale.Remove(entity);
        MatchTag.Remove(entity);
        Destroy.Remove(entity);
        Animation.Remove(entity);
        Destroy.Remove(entity);

        

    }

  
  
}