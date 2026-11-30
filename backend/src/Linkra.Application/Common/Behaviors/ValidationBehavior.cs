using FluentValidation;
using MediatR;

namespace Linkra.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        this.validators = validators;
    }
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }

}

/*IEnumerable<IValidator<TRequest>>	DI, bu command için kayıtlı tüm validator'ları verir. Hiç yoksa liste boş gelir.
if (!validators.Any()) return await next();	Validator'ı olmayan command'lar (ileride query'ler) doğrudan handler'a geçer
next()	"Sıradakine geç". Bu durumda handler.
throw new ValidationException(failures)	Tüm hatalar toplu olarak fırlatılır */