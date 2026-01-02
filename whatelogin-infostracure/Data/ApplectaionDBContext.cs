using book_vsilla.Models.AddViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using whateLogin.domain.entites;


namespace whatelogin_infostracure.Data
{
    public class ApplectaionDBContext : DbContext
    {
        public ApplectaionDBContext(DbContextOptions<ApplectaionDBContext> options)
            : base (options) { }
        
        public DbSet<Villa> villas { get; set; }
        public DbSet<VillaNumber> VillaNumbers { get; set; }
        public DbSet<Amenty> amenties { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Villa>().HasData(
                  new Villa
                  {
                      Id = 1,
                      Name = "Royal Villa",
                      Description = "Fusce 11 tincidunt maximus leo, sed scelerisque massa auctor sit amet. Donec ex mauris, hendrerit quis nibh ac, efficitur fringilla enim.",
                      image = "https://placehold.co/600x400",
                      occupancy = 4,
                      price = 200,
                      sqft = 550,
                  },
 new Villa
 {
     Id = 2,
     Name = "Premium Pool Villa",
     Description = "Fusce 11 tincidunt maximus leo, sed scelerisque massa auctor sit amet. Donec ex mauris, hendrerit quis nibh ac, efficitur fringilla enim.",
     image = "https://placehold.co/600x401",
     occupancy = 4,
     price = 300,
     sqft = 550,
 },
 new Villa
 {
     Id = 3,
     Name = "Luxury Pool Villa",
     Description = "Fusce 11 tincidunt maximus leo, sed scelerisque massa auctor sit amet. Donec ex mauris, hendrerit quis nibh ac, efficitur fringilla enim.",
     image = "https://placehold.co/600x402",
     occupancy = 4,
     price = 400,
     sqft = 750,
 });
            modelBuilder.Entity<VillaNumber>().HasData(
                new VillaNumber
                {
                    Villa_Number = 101,
                    VillaID = 1,
                },
                new VillaNumber
                {
                    Villa_Number = 102,
                    VillaID = 1,
                },
                new VillaNumber
                {
                    Villa_Number = 103,
                    VillaID = 1,
                },
                new VillaNumber
                {
                    Villa_Number = 104,
                    VillaID = 1,
                },
                new VillaNumber
                {
                    Villa_Number = 201,
                    VillaID = 2,
                },
                new VillaNumber
                {
                    Villa_Number = 202,
                    VillaID = 2,
                },
                new VillaNumber
                {
                    Villa_Number = 203,
                    VillaID = 2,
                },
                new VillaNumber
                {
                    Villa_Number = 204,
                    VillaID = 2,
                },
                new VillaNumber
                {
                    Villa_Number = 205,
                    VillaID = 2,
                },
                 new VillaNumber
                 {
                     Villa_Number = 301,
                     VillaID = 3,
                 },
                  new VillaNumber
                  {
                      Villa_Number = 302,
                      VillaID = 3,
                  },
                   new VillaNumber
                   {
                       Villa_Number = 303,
                       VillaID = 3,
                   },
                    new VillaNumber
                    {
                        Villa_Number = 304,
                        VillaID = 3,
                    },
                     new VillaNumber
                     {
                         Villa_Number = 305,
                         VillaID = 3,
                     }

                );
            modelBuilder.Entity<Amenty>().HasData(
          new Amenty
          {
              Id = 1,
              VillaID = 1,
              Name = "Private Pool"
          }, new Amenty
          {
              Id = 2,
              VillaID = 1,
              Name = "Microwave"
          }, new Amenty
          {
              Id = 3,
              VillaID = 1,
              Name = "Private Balcony"
          }, new Amenty
          {
              Id = 4,
              VillaID = 1,
              Name = "1 king bed and 1 sofa bed"
          },

          new Amenty
          {
              Id = 5,
              VillaID = 2,
              Name = "Private Plunge Pool"
          }, new Amenty
          {
              Id = 6,
              VillaID = 2,
              Name = "Microwave and Mini Refrigerator"
          }, new Amenty
          {
              Id = 7,
              VillaID = 2,
              Name = "Private Balcony"
          }, new Amenty
          {
              Id = 8,
              VillaID = 2,
              Name = "king bed or 2 double beds"
          },

          new Amenty
          {
              Id = 9,
              VillaID = 3,
              Name = "Private Pool"
          }, new Amenty
          {
              Id = 10,
              VillaID = 3,
              Name = "Jacuzzi"
          }, new Amenty
          {
              Id = 11,
              VillaID = 3,
              Name = "Private Balcony"
          });

        }

    }

}
