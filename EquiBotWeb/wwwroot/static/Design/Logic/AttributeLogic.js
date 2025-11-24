
//====================================================================================================================
//Method    :AttributeRouter
//Author    :Bucky Hunt
//Abstract  :Router for the Attribute Specific Functions
//====================================================================================================================
export class AttributeLogic
{
    static type = 'Attributes';

    //====================================================================================================================
    //Method    :Children
    //Author    :Bucky Hunt
    //Abstract  :returns text for Element tag attributes to be inserted in DOM
    //====================================================================================================================
    static renderTag (properties)
    {
        var propArray = [];

        for (var prop in properties)
        {
            if (properties[prop] !== undefined && prop !== 'text' && prop !== 'heading')
                propArray.push(this[prop].render);
        }

        return propArray.length > 0 ? propArray.join('') : "";
    }

    //====================================================================================================================
    //Method    :renderText
    //Author    :Bucky Hunt
    //Abstract  :returns text for Element text to be inserted in DOM
    //====================================================================================================================
    static renderText (text)
    {
        return text !== undefined ? this.text.render : "";
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes child attribute of tag by reference
    //====================================================================================================================
    static delete (properties, arg)
    {
        for (var prop in properties) 
        {
            if (properties[prop] == arg || prop === arg)
            {
                properties[arg] = undefined;

                prop === 'text' ? this.resetText() : this.resetTag()
            }
        }
        return this;
    }
}
