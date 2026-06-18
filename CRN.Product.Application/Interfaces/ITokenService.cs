using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRN.Product.Application.DTOs;

namespace CRN.Product.Application.Interfaces
{
    public interface ITokenService
    {
        
            LoginResponse GenerateTokens(string username);
        }
    }

