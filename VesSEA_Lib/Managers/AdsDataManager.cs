using VesSEA_Lib.Performers;

namespace VesSEA_Lib.Managers
{
    public class AdsDataManager : AdsManagerBase
    {
        public AdsDataManager(string _path) : base(_path) { }

        public void Hide(string originalPath, string vesSeaPath, bool dropSource = false)
        {
            AdsHider hider = new AdsHider();

        }
        public void Extract(string vesSeaPath, string originalPath, bool dropSource = false)
        {

        }

        public void DropAds()
        {

        }
    }
}
