
//====================================================================================================================
//Method    :GetCallerFunc
//Author    :Bucky Hunt
//Abstract  :Creates map from class members to logic functions
//====================================================================================================================
export function RegisterLogic(classType, logicType)
{
        if(classType.name === logicType.type)
        {
            classType.logic = Object.fromEntries(Object.getOwnPropertyNames(classType.prototype).map((prop) => 
            { 
                if(prop !== 'constructor')
                {
                    let func = function (classType, ...args)
                    {
                        try
                        {
                            return logicType[prop].call(classType, ...args);
                        }
                        catch(error)
                        {
                            throw new Error(logicType.name + " | " + prop + " | " + error);
                        }
                        
                    }

                    return [prop, func];
                }
            }).filter(entry => entry));
        }
        else
        {
            throw new Error('Class not compatible with Logic');
        }
}