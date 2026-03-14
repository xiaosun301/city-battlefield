using UnityEngine;
using System.Collections;

public class GrenadeScript : MonoBehaviour {

	[Header("Timer")]
	//Time before the grenade explodes
	[Tooltip("Time before the grenade explodes")]
	public float grenadeTimer = 5.0f;

	[Header("Explosion Prefabs")]
	//Explosion prefab//爆炸预制体
	public Transform explosionPrefab;

	[Header("Explosion Options")]
	//Radius of the explosion
	[Tooltip("The radius of the explosion force")]
	public float radius = 25.0F;//爆炸半径
	//Intensity of the explosion
	[Tooltip("The intensity of the explosion force")]
	public float power = 350.0F;//爆炸强度
	
	[Tooltip("爆炸伤害")]
	public float boomDamage = 120.0f;//爆炸伤害

	[Header("Throw Force")]
	[Tooltip("Minimum throw force")]
	public float minimumForce = 6000.0f;//最小投掷力
	[Tooltip("Maximum throw force")]
	public float maximumForce = 8000.0f;//最大投掷力
	private float throwForce;//投掷力变量

	[Header("Audio")]
	public AudioSource impactSound;

	private void Awake () 
	{
		//投掷力度
		throwForce = Random.Range(minimumForce, maximumForce);
		Debug.Log("Grenade Throw Force: " + throwForce);
		//施加自身旋转力
		GetComponent<Rigidbody>().AddRelativeTorque
		   (Random.Range(500, 1500), //X Axis
			Random.Range(0, 0),          //Y Axis
			Random.Range(0, 0)           //Z Axis
			* Time.deltaTime * 5000);
	}

	private void Start () 
	{
		//施加向前的的力
		GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * throwForce);

		//开始爆炸计时
		StartCoroutine (ExplosionTimer ());
	}

	private void OnCollisionEnter (Collision collision) 
	{
		//Play the impact sound on every collision
		impactSound.Play ();
	}

	private IEnumerator ExplosionTimer () 
	{
		//Wait set amount of time
		yield return new WaitForSeconds(grenadeTimer);

		
		RaycastHit checkGround;//检测地面
		if (Physics.Raycast(transform.position, Vector3.down, out checkGround, 5))
		{
			//实例化爆炸特效
			Instantiate(explosionPrefab, checkGround.point,
				Quaternion.FromToRotation(Vector3.forward, checkGround.normal));//从矢量一到矢量二的旋转
		}
		else
        {
			Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

			//Explosion force
			Vector3 explosionPos = transform.position;
			//以矢量一为原点，标量二为半径，返回所有碰撞体数组
			Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
			foreach (Collider hit in colliders) {
			Rigidbody rb = hit.GetComponent<Rigidbody> ();

			//对刚体施加一个从爆炸中心向外辐射的力
			if (rb != null)
				rb.AddExplosionForce(power * 5, explosionPos, radius, 3.0F,ForceMode.Impulse);//施加瞬时冲击力；
			if(hit.CompareTag("Enemy"))
            {
                var enemy = hit.gameObject.GetComponent<EnemyLifeState>();
				Vector3 enemyPoint = hit.transform.position;//敌人位置
				//计算距离爆炸中心的距离
				float distance = Vector3.Distance(explosionPos, enemyPoint);
				//根据距离计算伤害，距离越远伤害越低
				float damage = boomDamage * (1 - (distance / radius));
				if(enemy != null)
                {
                    enemy.TakeDamage(damage>0?Mathf.RoundToInt(damage):0);//调用敌人受伤方法(伤害值向上取整)
                }
			
			
			}

			//Destroy the grenade object on explosion
			Destroy (gameObject);
		}
	}
}