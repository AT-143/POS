package com.example.data.local

import android.content.Context
import androidx.room.Database
import androidx.room.Room
import androidx.room.RoomDatabase

@Database(
    entities = [
        CategoryEntity::class,
        ProductEntity::class,
        PendingOrderLineEntity::class
    ],
    version = 1,
    exportSchema = false
)
abstract class WaiterDatabase : RoomDatabase() {
    abstract fun waiterDao(): WaiterDao

    companion object {
        private const val DB_NAME = "chittibabu_waiter.db"

        @Volatile
        private var instance: WaiterDatabase? = null

        fun getInstance(context: Context): WaiterDatabase {
            return instance ?: synchronized(this) {
                instance ?: Room.databaseBuilder(
                    context.applicationContext,
                    WaiterDatabase::class.java,
                    DB_NAME
                )
                    .fallbackToDestructiveMigration(dropAllTables = true)
                    .build()
                    .also { instance = it }
            }
        }
    }
}
