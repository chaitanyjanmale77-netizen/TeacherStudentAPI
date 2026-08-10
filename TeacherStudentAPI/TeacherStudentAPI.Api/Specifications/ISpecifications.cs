using System.Linq.Expressions;

public interface ISpecifications<T>
{
    Expression<Func<T,bool>> Criteria{get;}
    List<Expression<Func<T,object>>> Includes{get;}

    Expression<Func<T,object>>? OrderBy{get;}

    Expression<Func<T,object>>? OrderByDescending{get;}

    int Skip {get;}

    int Take {get;}

    bool IsPagingEnabled {get;}
}