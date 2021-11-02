using Ardalis.GuardClauses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Common
{
    public class Money : ValueObject
    {
        public decimal Value { get; set; }
        public Money(decimal value)
        {
            Value = Guard.Against.NegativeOrZero(value, nameof(value));
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Math.Round(Value, 2);
        }
    }
}
