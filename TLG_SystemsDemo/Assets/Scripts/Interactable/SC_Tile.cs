using UnityEngine;

public abstract class Tile : Interactable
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

        GameObject attach = Instantiate(obj, mAttachLocation);
        mAttachedObject = attach;
        mAttachedObject.transform.localPosition = Vector3.zero;
    }

    public void DestroyAttachedObject()
    {
        if (!IsEmpty()) { return; }
        Destroy(mAttachedObject);
        mAttachedObject = null;
    }
}
