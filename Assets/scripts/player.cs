using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour {
	//variables
	public float moveSpeed;
	public GameObject PlayerMovePoint;
	public Transform pmr;
	private bool triggeringPMR;
	private bool moving;
	Animation anim;
	private bool triggeringEnemy;
	private GameObject eatingEnemy;
	public float attackTimer;
	private bool eating;
	private bool targetFood;
	private float damage; 
	public float minDamage;
	public float maxDamage;
	private bool attacked;
	private float currentAttackTimer;


	//functions
	void Start(){
		pmr = Instantiate (PlayerMovePoint.transform, this.transform.position, Quaternion.identity);
		pmr.GetComponent<BoxCollider> ().enabled = false;
		anim = GetComponent<Animation> ();
		currentAttackTimer = attackTimer;
	}


	void Update(){
		//player movement
		Plane playerPlane = new Plane (Vector3.up, transform.position);
		Ray ray = UnityEngine.Camera.main.ScreenPointToRay (Input.mousePosition);
		RaycastHit hit;
		float hitDistance = 0.0f;

		if (playerPlane.Raycast (ray, out hitDistance)) {
			Vector3 mousePosition = ray.GetPoint (hitDistance);
			if (Input.GetMouseButtonDown (0)) {
				moving = true;
				triggeringPMR = false;
				pmr.transform.position = mousePosition;
				pmr.GetComponent<BoxCollider> ().enabled = true;
			
				if (Physics.Raycast (ray, out hit)) {
					if (hit.collider.tag == "food") {
						eatingEnemy = hit.collider.gameObject;
						targetFood = true;
					}
				} 
				else {
					eatingEnemy = null;
					targetFood = false;
				}
				eatingEnemy = null;
				targetFood = false;
			
			}
		}

	
		if (moving)
			move ();
		else {
			if (eating) {
				eat ();
			} 
			else {
				Idel ();
			}
		}

		if (triggeringPMR) {
		
			moving = false;
		}
	
		if (triggeringEnemy) {
		
			eat ();
		}

		if (attacked) {
			currentAttackTimer -= 1 * Time.deltaTime;
		} 
		if(currentAttackTimer<=0) {
		currentAttackTimer = attackTimer;
			attacked = true;
		}

	}


	public void Idel(){
	
		anim.CrossFade ("stop");
	
	}


	public void move(){
		if (targetFood) {
			
			transform.position = Vector3.MoveTowards (transform.position, eatingEnemy.transform.position, moveSpeed);
			this.transform.LookAt (eatingEnemy.transform);
		} else {
			transform.position = Vector3.MoveTowards (transform.position, pmr.transform.position, moveSpeed);
			this.transform.LookAt (pmr.transform);
		}
		anim.CrossFade("walk");
	}

	public void eat(){
		if (eatingEnemy == null){
		return;}
		if (!attacked) {
			damage = Random.Range (minDamage, maxDamage);
			attacked = true;
		}
		anim.CrossFade ("eat");
		transform.LookAt (eatingEnemy.transform);
		}


	void OnTriggerEnter(Collider other){
		if (other.tag == "pmr") {
			triggeringPMR = true;
			}
		if (other.tag == "food") {
		
			triggeringEnemy = true;
			eatingEnemy = other.gameObject;   // FIX: set target food
        targetFood = true;
		}


			}


	void OnTriggerExit(Collider other){
		if (other.tag == "pmr") {
			triggeringPMR = false;
		}
	
		if (other.tag == "food") {

			triggeringEnemy = false;
			eatingEnemy = null;   // Clear reference
        targetFood = false;


		}
	
	}

}
