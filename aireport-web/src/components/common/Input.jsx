import React from 'react';
import './Input.css';

/**
 * Common Input Component
 * 
 * @param {Object} props
 * @param {string} [props.label] - Input label
 * @param {string} [props.error] - Error message
 * @param {string} [props.className] - Additional classes
 */
export default function Input({ label, error, className = '', ...props }) {
    return (
        <div className={`input-wrapper ${className}`}>
            {label && <label className="input-label" htmlFor={props.id}>{label}</label>}
            <input
                className={`input-field ${error ? 'input-field--error' : ''}`}
                {...props}
            />
            {error && <span className="input-error-msg">{error}</span>}
        </div>
    );
}
