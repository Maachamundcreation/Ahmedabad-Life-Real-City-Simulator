namespace AhmedabadLife.World
{
    /// <summary>
    /// Ahmedabad areas, built one by one. Numeric values are written into
    /// save files, so never renumber existing entries; only append new ones.
    /// </summary>
    public enum CityAreaId
    {
        Maninagar = 0,
        Riverfront = 1,
        OldCity = 2,
        SgHighway = 3,
        Vastrapur = 4,
        Satellite = 5,
        // Nikol is the first playable area. It was appended (not renumbered
        // into 0) so old save values keep their meaning; SaveData.Normalize
        // migrates old Maninagar (0) saves to Nikol.
        Nikol = 6
    }
}
