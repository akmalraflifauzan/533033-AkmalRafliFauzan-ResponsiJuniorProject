using System;
using System.Collections.Generic;
using System.Text;

namespace DevTracker
{
    public class FulltimeDeveloper : Developer
    {
        public override string ContractStatus
        {
            get { return "Fulltime"; }
        }

        public override string GetInfo()
        {
            return "Karyawan tetap: " + base.GetInfo();
        }
    }
}
