using Mal3ab.Domain.Enums;

namespace Mal3ab.Api.Contracts;

public record AddPitchRequest(string Name, PitchFormat Format, string Surface);
