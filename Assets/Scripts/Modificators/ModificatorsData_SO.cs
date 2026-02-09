using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Unit Modificators Data", menuName = "Modificators Data/Unit Modificators Data")]
public class ModificatorsData_SO : ScriptableObject
{
    public List<ColorModificator> colorModificators;
    public List<ShapeModificator> shapeModificators;
    public List<SizeModificator> sizeModificators;
}