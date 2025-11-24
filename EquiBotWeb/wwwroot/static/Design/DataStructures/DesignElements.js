import { Element } from "./Abstract/Element.js"

//***********************************************************************************************************
//Classes   :Containers
//Abstract  :Classes Used to act as Containers for Elements
//***********************************************************************************************************

//***********************************************************************************************************
//Classes   :Container
//Author    :Bucky Hunt
//Abstract  :Used to Create Container for Elements
//***********************************************************************************************************
export class Container extends Element
{
    constructor(options)
    {
        super(options, (tag, text, children) => children);
    }
}

//***********************************************************************************************************
//Classes   :Div
//Author    :Bucky Hunt
//Abstract  :Used to Create Div Element
//***********************************************************************************************************
export class Div extends Element
{
    constructor(options)
    {
        super(options, (tag, text, children) => `<div${tag}>${children}${text}</div>`);
    }
}

//***********************************************************************************************************
//Classes   :Table
//Author    :Bucky Hunt
//Abstract  :Used to Create and Fill Table Elements
//***********************************************************************************************************
export class Table extends Element
{    
    constructor(options)
    {
        super(options, (tag, text, children) => `<table${tag}>${children}</table>`);
    }
}

//***********************************************************************************************************
//Classes   :TableRow
//Author    :Bucky Hunt
//Abstract  :Used to Create Table Row Element
//***********************************************************************************************************
export class TableRow extends Element
{         
    constructor(options)
    {
        super(options, (tag, text, children) => `<tr${tag}>${children}</tr>`);
    }
}

//***********************************************************************************************************
//Classes   :TableHeader
//Author    :Bucky Hunt
//Abstract  :Used to Create Table Header Cell Element
//***********************************************************************************************************
export class TableHeader extends Element
{    
    constructor(options)
    {
        super(options, (tag, text, children) => `<th${tag}>${text}</th>`);
    }
}

//***********************************************************************************************************
//Classes   :TableData
//Author    :Bucky Hunt
//Abstract  :Used to Create Table Data Cell Element
//***********************************************************************************************************
export class TableData extends Element
{    
    constructor(options)
    {
        super(options, (tag, text, children) => `<td${tag}>${children}${text}</td>`);
    }
}

//***********************************************************************************************************
//Classes   :Views
//Abstract  :Classes Used to Provide a Display
//***********************************************************************************************************

//***********************************************************************************************************
//Classes   :Label
//Author    :Bucky Hunt
//Abstract  :Used to Create Label Element
//***********************************************************************************************************
export class Label extends Element
{       
    constructor(options)
    {
        super(options, (tag, text, children) => `<label${tag}>${children}${text}</label>`);
    }
}

//***********************************************************************************************************
//Classes   :Icon
//Author    :Bucky Hunt
//Abstract  :Used to Create Idiomatic Elements
//***********************************************************************************************************
export class Icon extends Element
{            
    constructor(options)
    {
        super(options, (tag, text, children) => `<i${tag}></i>`);
    }
}

//***********************************************************************************************************
//Classes   :Heading
//Author    :Bucky Hunt
//Abstract  :Used to Create Heading Elements
//***********************************************************************************************************
export class Heading extends Element
{
        
    constructor(options)
    {
        super(options, (tag, text, children) => `<${this.attributes.heading.render}${tag}>${text}</${this.attributes.heading.render}>`);

        if (!options?.heading) this.attributes.heading.set('H1');
    }
}

//***********************************************************************************************************
//Classes   :Header
//Author    :Bucky Hunt
//Abstract  :Used to Create Header Elements
//***********************************************************************************************************
export class Header extends Element
{    
    constructor(options)
    {
        super(options, (tag, text, children) => `<header${tag}>${text}</header>`);
    }
}

//***********************************************************************************************************
//Classes   :Footer
//Author    :Bucky Hunt
//Abstract  :Used to Create Footer Elements
//***********************************************************************************************************
export class Footer extends Element
{       
    constructor(options)
    {
        super(options, (tag, text, children) => `<footer${tag}>${children}${text}</footer>`);
    }
}

//***********************************************************************************************************
//Classes   :Img
//Author    :Bucky Hunt
//Abstract  :Used to Create Img Elements
//***********************************************************************************************************
export class Img extends Element
{
    constructor(options)
    {
        super(options, (tag, text, children) => `<img${tag}>`);
    }
}

//***********************************************************************************************************
//Classes   :Paragraph
//Author    :Bucky Hunt
//Abstract  :Used to Create Paragraph Elements
//***********************************************************************************************************
export class Paragraph extends Element
{
    constructor(options)
    {
        super(options, (tag, text, children) => `<p>${text}</p>`);
    }
}

//***********************************************************************************************************
//Classes   :Inputs
//Abstract  :Classes Used to House and Interact with Data
//***********************************************************************************************************

//***********************************************************************************************************
//Classes   :Text
//Author    :Bucky Hunt
//Abstract  :Used to Create Text Input Element
//***********************************************************************************************************
export class Text extends Element
{            
    constructor(options)
    {
        super(options, (tag, text, children) => `<input type="text"${tag}>`);
    }
}

//***********************************************************************************************************
//Classes   :Select
//Author    :Bucky Hunt
//Abstract  :Used to Create Select Input Element
//***********************************************************************************************************
export class Select extends Element
{          
    constructor(options)
    {
        super(options, (tag, text, children) => `<select${tag}>${children}</select>`);
    }
}

//***********************************************************************************************************
//Classes   :Options
//Author    :Bucky Hunt
//Abstract  :Used to Create Options that are used in Select Input Elements
//***********************************************************************************************************
export class Options extends Element
{              
    constructor(options)
    {
        super(options, (tag, text, children) => `<option${tag}>${text}</option>`);
    }
}

//***********************************************************************************************************
//Classes   :Radio
//Author    :Bucky Hunt
//Abstract  :Used to Create Radio Input Elements
//***********************************************************************************************************
export class Radio extends Element
{            
    constructor(options)
    {
        super(options, (tag, text, children) => `<input type="radio"${tag}>`);
    }
}

//***********************************************************************************************************
//Classes   :TextArea
//Author    :Bucky Hunt
//Abstract  :Used to Create TextArea Element
//***********************************************************************************************************
export class TextArea extends Element
{       
    constructor(options)
    {
        super(options, (tag, text, children) => `<textarea${tag}>${text}</textarea>`);
    }
}

//***********************************************************************************************************
//Classes   :CheckBox
//Author    :Bucky Hunt
//Abstract  :Used to Create CheckBox Input Element
//***********************************************************************************************************
export class CheckBox extends Element
{
    constructor(options)
    {
        super(options, (tag, text, children) => `<input type="checkbox"${tag}>${text}`);
    }
}

//***********************************************************************************************************
//Classes   :Number
//Author    :Bucky Hunt
//Abstract  :Used to Create Number Input Element
//***********************************************************************************************************
export class Number extends Element
{      
    constructor(options)
    {
        super(options, (tag, text, children) => `<input type="number"${tag}>`);
    }
}

//***********************************************************************************************************
//Classes   :Anchor
//Author    :Bucky Hunt
//Abstract  :Used to Create Anchor Element
//***********************************************************************************************************
export class Anchor extends Element
{        
    constructor(options)
    {
        super(options, (tag, text, children) => `<a${tag}>${children}${text}</a>`);

        if (!options?.href) this.attributes.href.set('javascript:void(0)');
    }
}

//***********************************************************************************************************
//Classes   :Button
//Author    :Bucky Hunt
//Abstract  :Used to Create Button Element
//***********************************************************************************************************
export class Button extends Element
{       
    constructor(options)
    {
        super(options, (tag, text, children) => `<button type="button"${tag}>${text}</button>`);
    }
}

//***********************************************************************************************************
//Classes   :Hidden
//Author    :Bucky Hunt
//Abstract  :Used to Create Hidden Input Elements
//***********************************************************************************************************
export class Hidden extends Element
{        
    constructor(options)
    {
        super(options, (tag, text, children) => `<input type="hidden"${tag} />`);
    }
}

//***********************************************************************************************************
//Classes   :General
//Abstract  :Classes Used to Provide General Functionality
//***********************************************************************************************************

//***********************************************************************************************************
//Classes   :Span
//Author    :Bucky Hunt
//Abstract  :Used to Create Span Element
//***********************************************************************************************************
export class Span extends Element
{   
    constructor(options)
    {
        super(options, (tag, text, children) => `<span${tag}>${children}${text}</span>`);
    }
}

//***********************************************************************************************************
//Classes   :Raw
//Author    :Bucky Hunt
//Abstract  :Used to Add Raw Text, Used When Text is Needed Between Elements that are Chained Together
//***********************************************************************************************************
export class Raw extends Element
{       
    constructor(options)
    {
        super(options, (tag, text, children) => `${text}`);
    }
}

//***********************************************************************************************************
//Classes   :UnorderedList
//Author    :Bucky Hunt
//Abstract  :Used to Create and Fill Unordered List Elements
//***********************************************************************************************************
export class UnorderedList extends Element
{        
    constructor(options)
    {
        super(options, (tag, text, children) => `<ul${tag}>${children}</ul>`);
    }
}

//***********************************************************************************************************
//Classes   :ListItem
//Author    :Bucky Hunt
//Abstract  :Used to Create and Fill Unordered List Elements
//***********************************************************************************************************
export class ListItem extends Element
{   
    constructor(options)
    {
        super(options, (tag, text, children) => `<li${tag}>${children}${text}</li>`);
    }
}

//***********************************************************************************************************
//Classes   :Event
//Author    :Bucky Hunt
//Abstract  :Children of EventDelegate. Represents and Gives Functionality to Individual Events
//***********************************************************************************************************
export class Event
{
    #active;
    #parent;

    set parent(value)
    {
        if(value.constructor.name === 'EventDelegate')
            this.#parent = value;
    }

    get active()
    {
        return this.#active;
    }

    constructor(event)
    {
        this.name       = event?.name;
        this.type       = event?.type;
        this.selector   = event?.selector;
        this.listener   = event?.listener;
    }

    on(data)
    {
        if (!this.active)
        {
            $(this.#parent.eventDelegate).on(this.type, this.selector, data, this.listener);
            this.#active = true;
        }
    }

    off()
    {
        if (this.active)
        {
            $(this.#parent.eventDelegate).off(this.type, this.selector, this.listener);
            this.#active = false;
        }
    }

    trigger()
    {
        this.active && $(this.selector).first().trigger(this.type);
    }


    update(data)
    {
        this.off();
        this.on(data);
    }
}