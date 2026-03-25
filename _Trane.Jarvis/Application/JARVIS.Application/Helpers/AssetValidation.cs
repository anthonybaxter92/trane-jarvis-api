using FluentValidation;
using JARVIS.Shared.Requests;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.Helpers
{
    /// <summary>
    /// AssetValidation
    /// </summary>
    public class AssetValidation<T>
    {
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="validator"></param>
        /// <param name="objectToValidate"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task Execute(IValidator<T> validator, T objectToValidate)
        {
            var validationResult = await validator.ValidateAsync(objectToValidate);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
        }
    }
}
