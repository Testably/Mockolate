## Release 1.0

### New Rules

 Rule ID       | Category | Severity | Notes                                                    
---------------|----------|----------|----------------------------------------------------------
 Mockolate0001 | Usage    | Error    | Verifications must be used                               
 Mockolate0002 | Usage    | Error    | Mock arguments must be mockable                          
 Mockolate0003 | Usage    | Warning  | Ref-struct usage is not supported on this compilation    
 Mockolate0004 | Usage    | Error    | Mocked types must use a single spelling                  

## Release 4.3.0

### New Rules

 Rule ID | Category | Severity | Notes 
---------|----------|----------|-------
 Mockolate0005 | Usage    | Error    | Logging setups and verifications need a mock that intercepts the log calls
 Mockolate0006 | Usage    | Warning  | A null argument for IParameters matches any parameters
 Mockolate0007 | Usage    | Warning  | A matcher is compared as a value
 Mockolate0010 | Usage    | Warning  | A mock test parameter cannot be created
 Mockolate0011 | Usage    | Warning  | An [AsDefault] parameter is ambiguous or invalid
 Mockolate0012 | Usage    | Warning  | A [Deferred] parameter is invalid
 Mockolate0013 | Usage    | Warning  | A [ValueFrom] parameter is invalid
 Mockolate0014 | Usage    | Warning  | A parameter with a value provider is invalid
 Mockolate0015 | Usage    | Error    | Memory cache setups and verifications need a mock that behaves like a cache
 Mockolate0016 | Usage    | Error    | A value collection could fill the parameter as a whole or element by element
 Mockolate0017 | Usage    | Warning  | A null or default literal for a value type matches another value
