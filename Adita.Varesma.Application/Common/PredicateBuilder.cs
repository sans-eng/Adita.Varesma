using System.Linq.Expressions;

namespace Adita.Varesma.Application.Common
{
    public static class PredicateBuilder
    {
        #region Nested types
        private sealed class ReplaceExpressionVisitor(Expression oldValue, Expression newValue) : ExpressionVisitor
        {
            #region Private fields
            private readonly Expression _oldValue = oldValue;
            private readonly Expression _newValue = newValue;
            #endregion Private fields

            #region Public methods
            public override Expression? Visit(Expression? node)
            {
                return node == _oldValue ? _newValue : base.Visit(node);
            }
            #endregion Public methods
        }
        #endregion Nested types

        #region Public methods
        public static Expression<Func<T, bool>> True<T>() => _ => true;

        public static Expression<Func<T, bool>> False<T>() => _ => false;

        public static Expression<Func<T, bool>> And<T>(
            this Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second)
        {
            return Compose(first, second, Expression.AndAlso);
        }

        public static Expression<Func<T, bool>> Or<T>(
            this Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second)
        {
            return Compose(first, second, Expression.OrElse);
        }
        #endregion Public methods

        #region Private methods
        private static Expression<Func<T, bool>> Compose<T>(
            Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second,
            Func<Expression, Expression, BinaryExpression> merge)
        {
            var parameter = Expression.Parameter(typeof(T), "x");

            var leftVisitor = new ReplaceExpressionVisitor(first.Parameters[0], parameter);
            var left = leftVisitor.Visit(first.Body)!;

            var rightVisitor = new ReplaceExpressionVisitor(second.Parameters[0], parameter);
            var right = rightVisitor.Visit(second.Body)!;

            return Expression.Lambda<Func<T, bool>>(merge(left, right), parameter);
        }
        #endregion Private methods
    }
}