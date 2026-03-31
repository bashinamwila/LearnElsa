using Csla;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    public partial class Organisation : BusinessBase<Organisation>
    {
        [Required]
        public partial string OrganisationId { get; set; }
        [Required]
        public partial string OrganisationName { get; set; }

        public partial byte[] TimeStamp { get;private set; }

       


    }
}
