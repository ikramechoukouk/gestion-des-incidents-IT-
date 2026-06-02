
using Microsoft.AspNetCore.Identity;
using GestionIncidents.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidents.Models
{

    public class Utilisateur : BaseUser
    {
        public string? Service { get; set; }
        public string? NumeroBureau { get; set; }
       
    }
}