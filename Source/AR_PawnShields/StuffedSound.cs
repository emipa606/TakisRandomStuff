using System.Xml;
using RimWorld;
using Verse;

namespace AR_PawnShields;

public class StuffedSound
{
    public SoundDef sound;

    public StuffCategoryDef stuffCategory;

    public void LoadDataFromXmlCustom(XmlNode xmlRoot)
    {
        if (xmlRoot.ChildNodes.Count != 1)
        {
            Log.Error("Misconfigured StuffedSound: " + xmlRoot.OuterXml);
            return;
        }

        DirectXmlCrossRefLoader.RegisterObjectWantsCrossRef(this, "stuffCategory", xmlRoot.Name);
        DirectXmlCrossRefLoader.RegisterObjectWantsCrossRef(this, "sound", xmlRoot.FirstChild?.Value);
    }
}