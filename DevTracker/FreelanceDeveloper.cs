using System;
using System.Collections.Generic;
using System.Text;

namespace DevTracker
{
    public class FreelanceDeveloper : Developer
    {
        public override string ContractStatus
        {
            get { return "Freelance"; }
        }

        public override string GetInfo()
        {
            return "Freelancer: " + base.GetInfo();
        }
    }
}
