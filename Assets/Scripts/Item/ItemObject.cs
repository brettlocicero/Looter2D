using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemObject : MonoBehaviour
{
	[Header("Item Settings")]
	[SerializeField] Transform pivotPoint;

	protected Vector3 lookDir;

	PlayerController2D pc;

    void Start()
    {
		pc = PlayerController2D.instance;
    }

	protected virtual void Update()
	{
		LookAtMouse();
	}

	void LookAtMouse() 
	{
		Vector3 mousePos = Mouse.current.position.ReadValue();

		lookDir = mousePos - Camera.main.WorldToScreenPoint(pivotPoint.transform.position);
		float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
		pivotPoint.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
		
		if (!pc.facingRight) transform.localScale = new Vector3(1f, -1f, 1f);
		else transform.localScale = Vector3.one;
	}
}
