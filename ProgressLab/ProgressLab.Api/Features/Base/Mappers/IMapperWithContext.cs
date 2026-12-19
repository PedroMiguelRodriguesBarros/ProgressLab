public interface IMapperWithContext<TSrc, TDest, TContext>
{
    TDest Map(TSrc src, TContext context);
}