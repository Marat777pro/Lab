using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BusinessObjects.BusinessRules
{
    public abstract class ValidationRule
    {
        public string FieldName { get; set; }
        public string Message { get; set; }

        protected ValidationRule(string fieldName, string message)
        {
            FieldName = fieldName;
            Message = message;
        }

        protected ValidationRule(string fieldName)
        {
            FieldName = fieldName;
            Message = $"Поле {fieldName} заполнено некорректно.";
        }

        protected object ExtractValue(DomainEntity target)
        {
            PropertyInfo info = target.GetType().GetProperty(FieldName);
            if (info == null) return null;
            return info.GetValue(target, null);
        }

        public abstract bool Check(DomainEntity target);
    }

    public class RegexRule : ValidationRule
    {
        private readonly string _pattern;

        public RegexRule(string fieldName, string pattern, string message) : base(fieldName, message)
        {
            _pattern = pattern;
        }

        public override bool Check(DomainEntity target)
        {
            object raw = ExtractValue(target);
            if (raw == null) return false;
            return Regex.IsMatch(raw.ToString().Trim(), _pattern);
        }
    }

    public class NotEmptyRule : ValidationRule
    {
        public NotEmptyRule(string fieldName, string message) : base(fieldName, message) { }

        public override bool Check(DomainEntity target)
        {
            object raw = ExtractValue(target);
            if (raw == null) return false;
            return !string.IsNullOrWhiteSpace(raw.ToString());
        }
    }

    public class NumberRangeRule : ValidationRule
    {
        private readonly double _min;
        private readonly double _max;

        public NumberRangeRule(string fieldName, double min, double max, string message) : base(fieldName, message)
        {
            _min = min;
            _max = max;
        }

        public override bool Check(DomainEntity target)
        {
            object raw = ExtractValue(target);
            if (raw == null) return false;
            double value = Convert.ToDouble(raw);
            return value >= _min && value <= _max;
        }
    }
}

namespace BusinessObjects
{
    using BusinessRules;

    public abstract class DomainEntity
    {
        private readonly List<ValidationRule> _validationRules = new List<ValidationRule>();
        private readonly List<string> _validationErrors = new List<string>();

        public List<string> ValidationErrors
        {
            get { return _validationErrors; }
        }

        public bool ValidateAll()
        {
            _validationErrors.Clear();
            bool status = true;

            for (int index = 0; index < _validationRules.Count; index++)
            {
                if (!_validationRules[index].Check(this))
                {
                    status = false;
                    _validationErrors.Add(_validationRules[index].Message);
                }
            }
            return status;
        }

        protected void RegisterRule(ValidationRule rule)
        {
            _validationRules.Add(rule);
        }
    }
}
