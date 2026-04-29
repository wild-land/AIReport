import React from 'react';
import './Button.css';

/**
 * Common Button Component
 * 
 * @param {Object} props
 * @param {string} [props.variant='secondary'] - primary, secondary, danger, ghost
 * @param {string} [props.size='md'] - sm, md, lg
 * @param {boolean} [props.block=false] - Full width
 * @param {boolean} [props.loading=false] - Loading state
 * @param {string} [props.className] - Additional classes
 * @param {React.ReactNode} props.children - Button content
 */
export default function Button({
    variant = 'secondary',
    size = 'md',
    block = false,
    loading = false,
    className = '',
    children,
    disabled,
    ...props
}) {
    const baseClass = 'btn';
    const variantClass = `btn--${variant}`;
    const sizeClass = `btn--${size}`;
    const blockClass = block ? 'btn--block' : '';

    return (
        <button
            className={`${baseClass} ${variantClass} ${sizeClass} ${blockClass} ${className}`}
            disabled={disabled || loading}
            {...props}
        >
            {loading && <span className="loading-spinner-sm"></span>} {/* Simplistic spinner */}
            {children}
        </button>
    );
}
