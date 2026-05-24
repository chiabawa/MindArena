using UnityEngine;
using UnityEditor;

public class AssignMaterialsEditor
{
    [MenuItem("Tools/Assign Book Materials")]
    static void AssignBookMaterials()
    {
        var book = GameObject.Find("ArcaneDuelistsTome");
        if (book == null)
        {
            Debug.LogError("ArcaneDuelistsTome not found in scene!");
            return;
        }

        var assigner = book.GetComponent<BookMaterialAssigner>();
        if (assigner == null)
        {
            assigner = book.AddComponent<BookMaterialAssigner>();
        }
        assigner.AssignMaterials();

        // Clean up component after use
        Object.DestroyImmediate(assigner);
        Debug.Log("Book materials assigned and component cleaned up.");
    }
}
