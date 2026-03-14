
public interface IState 
{
    void OnEnter();//启用逻辑
    void OnUpdate();//每帧更新
    void OnExit();//禁用逻辑
}
