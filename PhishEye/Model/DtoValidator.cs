using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace PhishEye.Model
{

    public class RequestDtoValidator : AbstractValidator<RequestDto>
    {
        public RequestDtoValidator()
        {
            RuleFor(x => x.AiRiskScore)
                .GreaterThanOrEqualTo(0).WithMessage("AI Risk Score must be greater than or equal to 0.")
                .LessThanOrEqualTo(100).WithMessage("AI Risk Score must not exceed 100.");

            RuleFor(x => x.NodeRiskScore)
                .GreaterThanOrEqualTo(0).WithMessage("Node Risk Score must be greater than or equal to 0.")
                .LessThanOrEqualTo(100).WithMessage("Node Risk Score must not exceed 100.");

            RuleFor(x => x.Reasons)
                .NotNull().WithMessage("Reasons cannot be null.")
                .Must(r => r.Count > 0).WithMessage("At least one reason must be provided.");

            RuleForEach(x => x.Reasons)
                .NotEmpty().WithMessage("Reason cannot be empty.");
        }
    }

}