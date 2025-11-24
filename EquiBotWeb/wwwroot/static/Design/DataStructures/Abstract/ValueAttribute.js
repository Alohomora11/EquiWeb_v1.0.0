
//***********************************************************************************************************
//Classes   :ValueAttribute
//Author    :Bucky Hunt
//Abstract  :Classes to handle attributes with a single value
//***********************************************************************************************************
export class ValueAttribute
{
    #content;
    #parent;
    #render;
    #isText;

    get render()
    {
        return this.#render(this.getValue());
    }

    //====================================================================================================================
    //Method    :Constructor
    //Author    :Bucky Hunt
    //Abstract  :Constructor for the class
    //====================================================================================================================
    constructor(parent, options, render, isText = false)
    {
        this.#parent = parent;
        this.#render = render;
        this.#isText = isText;
        this.set(options);
    }

    //====================================================================================================================
    //Method    :set
    //Author    :Bucky Hunt
    //Abstract  :sets value of instanced tag attribute
    //====================================================================================================================
    set(arg)
    {
        if (arg !== undefined && arg !== null)
        {
            this.#content = arg;
            this.#isText ? this.#parent.resetText() : this.#parent.resetTag();
        }
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes instanced tag attribute
    //====================================================================================================================
    delete()
    {
        this.#parent.delete(this);
    }

    //====================================================================================================================
    //Method    :getValue
    //Author    :Bucky Hunt
    //Abstract  :returns value of instanced tag attribute
    //====================================================================================================================
    getValue()
    {
        return this.#content === undefined ? "" : this.#content;
    }
}