using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityMenuApp.Models
{
    public partial class Teacher : ObservableObject
    {
        public int Id { get; set; }
        [ObservableProperty]
        private string name = "";
        [ObservableProperty]
        private string email = "";
    }
}
