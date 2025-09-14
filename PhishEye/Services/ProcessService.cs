using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PhishEye.Model;

namespace PhishEye.Services
{
    public class ProcessService
    {
        public ResponseDto ProcessRequest(RequestDto request)
        {
            if (request == null)
            {
                return new ResponseDto(null, 0, null, null, false);
            }

            // Example processing logic: Reverse the input string
            int aggregateScore = (request.AiRiskScore + request.NodeRiskScore) / 2;
            string verdict = aggregateScore switch
            {
                var score when score < 40 => "Benign",
                var score when score >= 40 && score < 70 => "Suspicious",
                var score when score > 70 => "Phishing",
                _ => "Safe",
            };

            // string reasonsJoined = request.Reasons != null && request.Reasons.Any()
            // ? string.Join(", ", request.Reasons)
            // : "no reason provided";

            return new ResponseDto(request.AnalyzedUrl, aggregateScore, request.Reasons, verdict);
        }
    }
}