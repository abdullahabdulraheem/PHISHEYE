using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhishEye.Model
{
    public record RequestDto(string? AnalyzedUrl, int AiRiskScore, int NodeRiskScore, List<string> Reasons)
    {
        
    }
    public record ResponseDto(string? AnalyzedUrl, int AggregateScore, List<string>? Reasons, string? Verdict, bool IsSuccessful = true)
    {
        
    }
}