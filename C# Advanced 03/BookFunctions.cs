using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_03
{
    internal class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            if(B is not null)
            {
                return B.Title;
            }
            else
            {
                return "not found ";
            }
        }
        public static string GetAuthors(Book B)
        {
            if (B is not null || B.Authors is not null)
            {
                return $"Authors: {string.Join(", ", B.Authors)}";

            }
            else
            {
                return "not found ";
            }
        }
        public static string GetPrice(Book B)
        {
            if (B is not null)
            {
                return $"Price : {B.Price}";
            }
            else
            {
                return "not found ";
            }
        }

    }

    }
