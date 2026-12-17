using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace DevTracker
{
   
    public abstract class Developer
    {
        private int idDev;
        private string devName = "";
        private int idProject;
        private int featuresCompleted;
        private int bugCount;

        public int IdDev
        {
            get { return idDev; }
            set { idDev = value; }
        }

        public string DevName
        {
            get { return devName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Developer name tidak boleh kosong!");
                if (value.Trim().Length > 50)
                    throw new ArgumentException("Developer name maksimal 50 karakter!");
                devName = value.Trim();
            }
        }

        public int IdProject
        {
            get { return idProject; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Project harus dipilih!");
                idProject = value;
            }
        }

        public int FeaturesCompleted
        {
            get { return featuresCompleted; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Features done tidak boleh negatif!");
                featuresCompleted = value;
            }
        }

        public int BugCount
        {
            get { return bugCount; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Bug count tidak boleh negatif!");
                bugCount = value;
            }
        }

        // Setiap class turunan WAJIB menentukan status kontraknya sendiri
        public abstract string ContractStatus { get; }

        // Bisa di-override oleh class turunan
        public virtual string GetInfo()
        {
            return DevName + " (" + ContractStatus + ")";
        }
    }
}

