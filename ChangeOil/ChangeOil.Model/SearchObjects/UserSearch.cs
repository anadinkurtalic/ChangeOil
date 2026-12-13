namespace ChangeOil.Model.SearchObjects
{
    public class UserSearch : BaseSearchObject
    {
        /// <summary>Search by email (partial match, case-insensitive).</summary>
        public string? Email { get; set; }

        /// <summary>Search by username (partial match).</summary>
        public string? Username { get; set; }

        /// <summary>Search by first or last name (partial match).</summary>
        public string? Name { get; set; }

        /// <summary>Filter by active/inactive users.</summary>
        public bool? IsActive { get; set; }
    }
}
