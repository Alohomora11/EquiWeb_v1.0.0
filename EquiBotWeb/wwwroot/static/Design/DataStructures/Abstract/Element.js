import { ElementLogic  } from "../../Logic/ElementLogic.js"
import { Attributes    } from "../SubStructures/Attributes.js"
import { RegisterLogic } from "../../Constants/Constants.js"

//***********************************************************************************************************
//Class     :Element
//Author    :Bucky Hunt
//Abstract  :Class that all HTML elements inherit properties from
//***********************************************************************************************************
export class Element
{
    static init()
    {
        RegisterLogic(this, ElementLogic);
    }

    #attributes;
    #children;
    #render;

    get attributes() 
    {
        return this.#attributes;
    }
    get children()
    {
        return this.#children === undefined ? this.#children = {} : this.#children;
    }
    get render()
    {
        return this.#render(this.renderTag(), this.renderText(), this.renderChildren());
    }

    //====================================================================================================================
    //Method    :Constructor
    //Author    :Bucky Hunt
    //Abstract  :Constructor for the class
    //====================================================================================================================
    constructor(options, render)
    {      
        this.#children      = {};
        this.#render        = render;
        this.#attributes    = new Attributes(options);

        if (options?.handle)
        {
            this.handle = options.handle;
            if (!options?.id) this.attributes.id.set(options.handle);
        }
    }

    //====================================================================================================================
    //Method    :renderTag
    //Author    :Bucky Hunt
    //Abstract  :calls renderTag from attributes instance
    //====================================================================================================================
    renderTag()
    {
        return this.#attributes.renderTag;
    }

    //====================================================================================================================
    //Method    :renderText
    //Author    :Bucky Hunt
    //Abstract  :calls renderText from attributes instance
    //====================================================================================================================
    renderText()
    {
        return this.#attributes.renderText;
    }

    //====================================================================================================================
    //Method    :renderChildren
    //Author    :Bucky Hunt
    //Abstract  :Iterates children of html object and returns text that can be inserted in DOM
    //====================================================================================================================
    renderChildren()
    {
        return Element.logic.renderChildren(this);
    }

    //====================================================================================================================
    //Method    :addIf
    //Author    :Bucky Hunt
    //Abstract  :adds elements if condition is met, ignored otherwise
    //====================================================================================================================
    addIf(condition, ...child)
    {
        return Element.logic.addIf(this, condition, ...child) 
    }

    //====================================================================================================================
    //Method    :add
    //Author    :Bucky Hunt
    //Abstract  :add element as child to another element
    //====================================================================================================================
    add(...child)
    {
        return Element.logic.add(this, ...child);
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes child elements
    //====================================================================================================================
    delete(name)
    {
        return Element.logic.delete(this, name);
    }

    //====================================================================================================================
    //Method    :findHandle
    //Author    :Bucky Hunt
    //Abstract  :searches html object for specific handle and returns the object reference
    //====================================================================================================================
    findHandle(handle)
    {
        return Element.logic.findHandle(this, handle);
    }

    //====================================================================================================================
    //Method    :reRender
    //Author    :Bucky Hunt
    //Abstract  :renders html object in place of html in DOM
    //====================================================================================================================
    reRender()
    {
        return Element.logic.reRender(this);
    }

    //====================================================================================================================
    //Method    :getEvents
    //Author    :Bucky Hunt
    //Abstract  :searches html object for Events and returns them in an object
    //====================================================================================================================
    getEvents(callerClass)
    {
        return Element.logic.getEvents(this, callerClass);
    }

    bindBody(obj)
    {
        const htmlMap = 
        {
            DIV:    'innerHTML',
            INPUT: 
            {
                checkbox:   'checked',
                select:     'selected'
            }
        };

        let proxy = new Proxy(obj,
        {
            get: (target, arg) =>
            {
                var element;

                if(arg in target) element = document.getElementById(arg);

                if(element)
                {
                    if(typeof htmlMap[element.tagName] === 'string')
                    {
                        if(element.classList.contains('sumNote'))
                        {
                            return $(element)?.summernote('code');
                        }
                        else
                        {
                            return element[htmlMap[element.tagName]];
                        }
                        
                    }
                    else
                    {
                        return element[htmlMap.INPUT[element.type]] || element.value;
                    }                 
                }

                return undefined;
            },
            set: (target, arg, value) =>
            {
                var element;

                if(arg in target) element = document.getElementById(arg);

                if(element)
                {
                    if(typeof htmlMap[element.tagName] === 'string')
                    {
                        if(element.classList.contains('sumNote'))
                        {
                            $(element)?.summernote('code', value);
                        }
                        else
                        {
                            element[htmlMap[element.tagName]] = value;
                        }
                    }
                    else
                    {
                        if(htmlMap.INPUT[element.type] !== undefined)
                        {
                            element[htmlMap.INPUT[element.type]] = value;
                        }
                        else
                        {
                            element.value = value;   
                        }
                    }                 
                }
                return true;
            }

        });

        return proxy;
    }
}
Element.init();
