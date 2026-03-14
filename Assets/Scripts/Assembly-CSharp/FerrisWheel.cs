using UnityEngine;

public class FerrisWheel : MonoBehaviour
{
	public Transform wheel;
	public float rotateSpeed = 90f;
	public Vector3 rotateAxis = Vector3.back;
	public Transform[] seats;

	private void Update()
	{
		wheel.Rotate(rotateAxis * rotateSpeed * Time.deltaTime);//轮旋转
		Transform[] array = seats;
		foreach (Transform transform in array)
		{
			transform.eulerAngles = Vector3.zero;//保证座椅竖直
		}
	}
}
// using UnityEngine;

// public class FerrisWheel : MonoBehaviour
// {
//     public Transform wheel;
//     public float rotateSpeed = 90f;
//     public Vector3 rotateAxis = Vector3.back;
//     public Transform[] seats;
    
//     // 新增：存储每个座椅上的玩家
//     private GameObject[] seatedPlayers;
//     private FerrisSeatTrigger[] seatTriggers;
//     private Quaternion[] seatInitialRotations;
//     private bool[] seatRotationLocked;

//     private void Start()
//     {
//         seatedPlayers = new GameObject[seats.Length];
//         seatTriggers = new FerrisSeatTrigger[seats.Length];
//         seatInitialRotations = new Quaternion[seats.Length];
//         seatRotationLocked = new bool[seats.Length];
        
//         // 为每个座椅添加触发器检测脚本
//         for (int i = 0; i < seats.Length; i++)
//         {
//             // 记录座椅初始旋转
//             seatInitialRotations[i] = seats[i].rotation;
            
//             // 添加刚体并锁定旋转，这是防抖动的关键
//             Rigidbody seatRb = seats[i].gameObject.GetComponent<Rigidbody>();
//             if (seatRb == null)
//             {
//                 seatRb = seats[i].gameObject.AddComponent<Rigidbody>();
//             }
//             seatRb.isKinematic = true; // 设置为运动学刚体
//             seatRb.interpolation = RigidbodyInterpolation.Interpolate; // 插值减少抖动
            
//             // 添加盒形碰撞体作为触发器
//             BoxCollider triggerCollider = seats[i].gameObject.AddComponent<BoxCollider>();
//             triggerCollider.isTrigger = true;
//             triggerCollider.size = new Vector3(2f, 2f, 2f);
//             triggerCollider.center = Vector3.zero;
            
//             // 添加触发器检测脚本
//             FerrisSeatTrigger trigger = seats[i].gameObject.AddComponent<FerrisSeatTrigger>();
//             trigger.SetSeatIndex(i, this);
//             seatTriggers[i] = trigger;
//         }
//     }

//     private void Update()
//     {
//         // 旋转摩天轮
//         wheel.Rotate(rotateAxis * rotateSpeed * Time.deltaTime);
        
//         // 保持座椅竖直 - 使用更稳定的方法
//         StabilizeSeats();
        
//         // 更新已坐玩家的位置
//         UpdateSeatedPlayers();
        
//         // 检查玩家离开座椅的输入
//         CheckForExitInput();
//     }
    
//     private void FixedUpdate()
//     {
//         // 在FixedUpdate中额外稳定座椅，与物理系统同步
//         FixedStabilizeSeats();
//     }
    
//     private void StabilizeSeats()
//     {
//         // 只在需要时更新座椅旋转，减少不必要的计算
//         for (int i = 0; i < seats.Length; i++)
//         {
//             if (!seatRotationLocked[i])
//             {
//                 // 方法1：使用Slerp平滑过渡到目标旋转
//                 Quaternion targetRotation = Quaternion.Euler(0, seats[i].eulerAngles.y, 0);
//                 seats[i].rotation = Quaternion.Slerp(seats[i].rotation, targetRotation, 0.3f);
                
//                 // 如果接近目标旋转，锁定以减少计算
//                 if (Quaternion.Angle(seats[i].rotation, targetRotation) < 0.1f)
//                 {
//                     seatRotationLocked[i] = true;
//                     seats[i].rotation = targetRotation;
//                 }
//             }
//         }
//     }
    
//     private void FixedStabilizeSeats()
//     {
//         // 在物理更新中强制稳定，防止物理系统干扰
//         for (int i = 0; i < seats.Length; i++)
//         {
//             if (seatRotationLocked[i])
//             {
//                 // 已锁定的座椅直接设置目标旋转
//                 seats[i].rotation = Quaternion.Euler(0, seats[i].eulerAngles.y, 0);
//             }
//         }
//     }
    
//     private void UpdateSeatedPlayers()
//     {
//         for (int i = 0; i < seatedPlayers.Length; i++)
//         {
//             if (seatedPlayers[i] != null)
//             {
//                 // 使用更平滑的位置更新
//                 Vector3 targetPosition = seats[i].position + Vector3.up * 1.5f;
                
//                 // 使用Lerp平滑移动，而不是直接设置位置
//                 seatedPlayers[i].transform.position = Vector3.Lerp(
//                     seatedPlayers[i].transform.position, 
//                     targetPosition, 
//                     0.5f
//                 );
//             }
//         }
//     }
    
//     private void CheckForExitInput()
//     {
//         for (int i = 0; i < seatedPlayers.Length; i++)
//         {
//             if (seatedPlayers[i] != null && Input.GetKeyDown(KeyCode.Space))
//             {
//                 PlayerExitSeat(i, seatedPlayers[i]);
//             }
//         }
//     }
    
//     public void PlayerEnterSeat(int seatIndex, GameObject player)
//     {
//         if (seatIndex >= 0 && seatIndex < seatedPlayers.Length && seatedPlayers[seatIndex] == null)
//         {
//             seatedPlayers[seatIndex] = player;
            
//             // 解锁座椅旋转，重新开始稳定过程
//             seatRotationLocked[seatIndex] = false;
            
//             // 禁用Character Controller
//             CharacterController characterController = player.GetComponent<CharacterController>();
//             if (characterController != null)
//             {
//                 characterController.enabled = false;
//             }
            
//             // 禁用玩家移动脚本
//             MonoBehaviour movementScript = player.GetComponent<MonoBehaviour>();
//             if (movementScript != null && movementScript.enabled)
//             {
//                 movementScript.enabled = false;
//             }
            
//             // 不设置父子关系，改为手动同步位置（减少抖动）
//             // player.transform.SetParent(seats[seatIndex]);
            
//             Debug.Log($"玩家进入座椅 {seatIndex}");
//         }
//     }
    
//     public void PlayerExitSeat(int seatIndex, GameObject player)
//     {
//         if (seatIndex >= 0 && seatIndex < seatedPlayers.Length && seatedPlayers[seatIndex] == player)
//         {
//             seatedPlayers[seatIndex] = null;
            
//             // 重新启用Character Controller
//             CharacterController characterController = player.GetComponent<CharacterController>();
//             if (characterController != null)
//             {
//                 characterController.enabled = true;
//             }
            
//             // 重新启用玩家移动脚本
//             MonoBehaviour movementScript = player.GetComponent<MonoBehaviour>();
//             if (movementScript != null)
//             {
//                 movementScript.enabled = true;
//             }
            
//             // 给玩家一个小推力，避免卡住
//             Rigidbody playerRb = player.GetComponent<Rigidbody>();
//             if (playerRb != null)
//             {
//                 playerRb.velocity = seats[seatIndex].forward * 2f;
//             }
            
//             Debug.Log($"玩家离开座椅 {seatIndex}");
//         }
//     }
    
//     public bool IsSeatOccupied(int seatIndex)
//     {
//         return seatIndex >= 0 && seatIndex < seatedPlayers.Length && seatedPlayers[seatIndex] != null;
//     }
// }