namespace proyect.application.Services;

public static class ReglaAlerta
{
    public static bool EsAlerta(double score, double threshold) => score > threshold;

    public static bool Coherente(bool candidate, bool noise, double score, double threshold) =>
        candidate == EsAlerta(score, threshold) || candidate == (noise && score > threshold) || candidate == (noise || score > threshold);
}
