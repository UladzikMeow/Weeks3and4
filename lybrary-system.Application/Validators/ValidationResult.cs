namespace lybrary_system.Application.Validation
{
    public class ValidationResult
    {
        public bool IsValid => !Errors.Any();
        public List<string> Errors { get; } = new List<string>();

        public void AddError(string massage) => Errors.Add(massage);

        public override string ToString() => string.Join("; ", Errors);
        
    }
}
