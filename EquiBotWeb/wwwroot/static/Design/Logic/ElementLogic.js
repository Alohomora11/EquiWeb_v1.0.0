import { EventDelegate } from "../GeneralFunctions/Events.js"

//====================================================================================================================
//Method    :ElementRouter
//Author    :Bucky Hunt
//Abstract  :Router for the Element Specific Functions
//====================================================================================================================
export class ElementLogic
{
    static type = 'Element';

    //====================================================================================================================
    //Method    :renderChildren
    //Author    :Bucky Hunt
    //Abstract  :Iterates children of html object and returns text that can be inserted in DOM
    //====================================================================================================================
    static renderChildren()
    {
        var childArray = [];

        for (var child in this.children)
        {
            childArray.push(this.children[child]?.render);
        }

        return childArray.join('');
    }

    //====================================================================================================================
    //Method    :addIf
    //Author    :Bucky Hunt
    //Abstract  :adds elements if condition is met, ignored otherwise
    //====================================================================================================================
    static addIf(condition, ...child)
    {
        if(condition)
        {
            return this.add(...child);
        }
        else
        {
            return this;
        }
    }

    //====================================================================================================================
    //Method    :add
    //Author    :Bucky Hunt
    //Abstract  :add element as child to another element
    //====================================================================================================================
    static add (...child)
    {
        child.forEach((elem) =>
        {
            if (elem instanceof Object)
            {           
                let name = elem?.handle ? elem.handle : `${elem.constructor.name}${Object.keys(this.children).length}`;
                this.children[`${name}`] = elem;

                if (elem.constructor.name === 'Event' && !elem?.selector)
                {
                    elem.selector = '#' + this.attributes.id.getValue();
                }
            }
        });

        return this;
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes child elements
    //====================================================================================================================
    static delete (name)
    {
        if (this.children[name] !== undefined)
        {
            delete this.children[name];
        }
        else if (name === undefined)
        {
            Object.keys(this.children).forEach((prop) => delete this.children[prop]);
        }
        return this;
    }

    //====================================================================================================================
    //Method    :findHandle
    //Author    :Bucky Hunt
    //Abstract  :searches html object for specific handle and returns the object reference
    //====================================================================================================================
    static findHandle (handle)
    {
        function innerFindHandle(caller, handle)
        {
            return Object.entries(caller?.children)
                .reduce((acc, [key, value]) => (key === handle)
                    ? acc.concat(value)
                    : (typeof value?.children === 'object')
                        ? acc.concat(innerFindHandle(value, handle))
                        : acc
                    , []);

        }
        return innerFindHandle(this, handle)?.[0];
    }

    //====================================================================================================================
    //Method    :reRender
    //Author    :Bucky Hunt
    //Abstract  :renders html object in place of html in DOM
    //====================================================================================================================
    static reRender ()
    {
        if (this.attributes.id.output !== "")
        {
            var id = '#' + this.attributes.id.getValue();
            $(id).replaceWith(this.render);
        }
        return this;
    }

    //====================================================================================================================
    //Method    :getEvents
    //Author    :Bucky Hunt
    //Abstract  :searches html object for Events and returns them in an object
    //====================================================================================================================
    static getEvents (callerClass)
    {
        function innerGetEvents(caller)
        {
            return Object.entries(caller?.children)
                .reduce((acc, [key, value]) => (key.startsWith('Event'))
                    ? acc.concat(value)
                    : (typeof value?.children === 'object')
                        ? acc.concat(innerGetEvents(value))
                        : acc
                    , []);

        }
        var events = innerGetEvents(this);

        const eventDel = callerClass?.Parent?.Events ? callerClass.Parent.Events : new EventDelegate('#' + this.attributes.id.getValue());

        if(callerClass?.constructor?.name)
        {
            eventDel.addGroup(callerClass.constructor.name)
            events.forEach(e => eventDel[callerClass.constructor.name].addEvent(e));
        }
        else
        {
            events.forEach(e => eventDel.addEvent(e));
        }
        return eventDel;
    }
}

