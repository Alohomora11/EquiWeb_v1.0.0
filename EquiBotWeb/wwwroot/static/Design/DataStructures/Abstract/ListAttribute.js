
//***********************************************************************************************************
//Classes   :ListAttribute
//Author    :Bucky Hunt
//Abstract  :Classes to handle attributes with a list of values
//***********************************************************************************************************
export class ListAttribute
{
    #content;
    #parent;
    #render;

    get render()
    {
        return this.#render(this.getValue());
    }

    //====================================================================================================================
    //Method    :Constructor
    //Author    :Bucky Hunt
    //Abstract  :Constructor for the class
    //====================================================================================================================
    constructor(parent, options, render)
    {
        this.#parent    = parent;
        this.#render    = render;
        this.add(options);
    }

    //====================================================================================================================
    //Method    :add
    //Author    :Bucky Hunt
    //Abstract  :adds value to list of values for instanced tag attributes
    //====================================================================================================================
    add(arg)
    {
        if (arg !== undefined && arg !== null)
        {
            if (this.#content?.length > 0)
            {
                this.#content.push(arg);
            }
            else
            {
                this.#content = arg.includes(';')
                    ? arg.replace(/; /g, ';,').split(',')
                    : arg.split(' ');
            }

            this.#parent.resetTag();
        }
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes specific values out of list of attribtues
    //====================================================================================================================
    delete(arg)
    {
        if (arg === undefined)
        {
            this.#parent.delete(this);
        }
        else if (this.#content?.length > 0)
        {
            this.#content = this.#content.filter(c => c !== arg);
        }
    }

    //====================================================================================================================
    //Method    :getValue
    //Author    :Bucky Hunt
    //Abstract  :returns value of instanced tag attribute
    //====================================================================================================================
    getValue()
    {
        return this.#content?.length > 0 ? this.#content.join(' ') : "";
    }
}