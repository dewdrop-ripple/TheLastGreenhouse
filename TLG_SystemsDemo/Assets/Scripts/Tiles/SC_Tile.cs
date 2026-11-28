using UnityEngine;

public abstract class Tile : MonoBehaviour
{
    public enum Type { DIRT, FLOOR, STRUCTURE }

    protected Renderer mRenderer;

    [SerializeField] protected Type mType;
    [SerializeField] protected GameObject mAttachedObject = null;
    [SerializeField] protected Transform mAttachLocation;


    protected void Start()
    {
        mRenderer = GetComponent<Renderer>();
    }

    
    // UTILITY FUNCTIONS

    public Type GetTileType() { return mType; }
    public bool IsEmpty() { return mAttachedObject == null; }

    public void AttachObject(GameObject obj)
    {
        if (!IsEmpty()) { return; }
        mAttachedObject = obj;
        mAttachedObject.transform.position = mAttachLocation.position;
        mAttachedObject.transform.rotation = mAttachLocation.rotation;
    }

    public void DestroyAttachedObject()
    {
        if (!IsEmpty()) { return; }
        Destroy(mAttachedObject);
        mAttachedObject = null;
    }

    public abstract void Interact(Player player);
}
