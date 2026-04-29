import React from 'react';
import './Card.css';

/**
 * Common Card Component
 */
export default function Card({ title, extra, children, className = '', ...props }) {
    return (
        <div className={`card ${className}`} {...props}>
            {(title || extra) && (
                <div className="card-header">
                    {title && <div className="card-title">{title}</div>}
                    {extra && <div className="card-actions">{extra}</div>}
                </div>
            )}
            <div className="card-body">
                {children}
            </div>
        </div>
    );
}
